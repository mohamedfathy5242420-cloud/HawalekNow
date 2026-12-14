using Hangfire;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Diagnostics;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text.Json;
using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace HawalekNow.Infrastructure.Shared.Messaging;

public sealed class OutboxPump(HawalekDbContext context, IEnumerable<IOutboxHandler> handlers, TimeProvider clock,
    ILogger<OutboxPump>? logger = null, CorrelationContext? correlation = null)
{
    [Queue("identity")]
    [AutomaticRetry(Attempts = 0)]
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            for (var count = 0; count < 25; count++)
            {
                var message = await ClaimAsync(cancellationToken);
                if (message is null)
                    return;
                await ProcessAsync(message, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            throw new InvalidOperationException("Background processing failed.");
        }
    }

    private async Task ProcessAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        var trace = correlation ?? new CorrelationContext();
        var previous = trace.Id;
        trace.Initialize(message.CorrelationId);
        using var scope = logger?.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = trace.Id });
        var start = Stopwatch.GetTimestamp();
        var outcome = "Failed";
        var code = "delivery.failed";
        logger?.LogInformation(OutboxLog.Started, message.Id, message.Attempts);
        try
        {
            var handler = handlers.Single(value => value.Kind == message.Kind);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(90), clock);
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
            var result = await handler.HandleAsync(message.Id, message.ProtectedPayload, linked.Token);
            var acknowledged = await context.Set<OutboxMessage>()
                .Where(value => value.Id == message.Id && value.LeaseId == message.LeaseId && value.State == OutboxState.Processing)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(value => value.State, result == OutboxHandlingResult.Completed ? OutboxState.Sent : OutboxState.Suppressed)
                    .SetProperty(value => value.ProtectedPayload, "")
                    .SetProperty(value => value.LeaseId, (Guid?)null)
                    .SetProperty(value => value.LeaseUntil, (DateTimeOffset?)null)
                    .SetProperty(value => value.LastFailureCode, (string?)null), cancellationToken);
            outcome = acknowledged == 0 ? "LeaseLost" : result == OutboxHandlingResult.Completed ? "Completed" : "Suppressed";
            code = "none";
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            outcome = "Canceled";
            code = "none";
            throw;
        }
        catch (Exception error)
        {
            var invalid = error is CryptographicException or FormatException or JsonException;
            var terminal = invalid || message.Attempts >= 10;
            code = invalid ? "message.invalid" : "delivery.failed";
            var retryAt = clock.GetUtcNow().AddSeconds(Math.Min(300, 5 * Math.Pow(2, Math.Min(message.Attempts, 6))));
            var updated = await context.Set<OutboxMessage>()
                .Where(value => value.Id == message.Id && value.LeaseId == message.LeaseId && value.State == OutboxState.Processing)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(value => value.State, terminal ? OutboxState.Failed : OutboxState.Pending)
                    .SetProperty(value => value.NextAttemptAt, retryAt)
                    .SetProperty(value => value.LeaseId, (Guid?)null)
                    .SetProperty(value => value.LeaseUntil, (DateTimeOffset?)null)
                    .SetProperty(value => value.LastFailureCode, code), cancellationToken);
            outcome = updated == 0 ? "LeaseLost" : terminal ? "DeadLetter" : "Retry";
        }
        finally
        {
            // Fixed schemas only: never log kind/payload/subject/recipient/reason or the exception.
            logger?.LogInformation(OutboxLog.Finished, message.Id, message.Attempts, outcome, code,
                Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            trace.Initialize(previous);
            context.ChangeTracker.Clear();
        }
    }

    public async Task<OutboxMessage?> ClaimAsync(CancellationToken cancellationToken)
    {
        await using var transaction = await context.BeginAsync(cancellationToken);
        var now = clock.GetUtcNow();
        // A crashed tenth attempt must not become an eleventh when its lease expires.
        await context.Set<OutboxMessage>()
            .Where(value => value.Attempts >= 10 && (value.State == OutboxState.Pending ||
                value.State == OutboxState.Processing && (value.LeaseUntil == null || value.LeaseUntil <= now)))
            .ExecuteUpdateAsync(setters => setters.SetProperty(value => value.State, OutboxState.Failed)
                .SetProperty(value => value.LeaseId, (Guid?)null)
                .SetProperty(value => value.LeaseUntil, (DateTimeOffset?)null)
                .SetProperty(value => value.LastFailureCode, "delivery.exhausted"), cancellationToken);
        var message = await context.Set<OutboxMessage>().FromSqlInterpolated($"""
            SELECT TOP(1) * FROM [operations].[Outbox] WITH (UPDLOCK,READPAST,ROWLOCK)
            WHERE [Attempts]<10 AND (([State]={(int)OutboxState.Pending} AND [NextAttemptAt]<={now})
               OR ([State]={(int)OutboxState.Processing} AND ([LeaseUntil] IS NULL OR [LeaseUntil]<={now})))
            ORDER BY [CreatedAt],[Id]
            """).SingleOrDefaultAsync(cancellationToken);
        if (message is null)
        {
            await transaction.CommitAsync(cancellationToken);
            return null;
        }
        message.State = OutboxState.Processing;
        message.LeaseId = Guid.CreateVersion7();
        message.LeaseUntil = now.AddMinutes(2);
        message.Attempts++;
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        context.Entry(message).State = EntityState.Detached;
        return message;
    }
}
