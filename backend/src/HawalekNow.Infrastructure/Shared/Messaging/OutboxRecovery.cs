using System.Security.Cryptography;
using System.Text.Json;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Shared.Messaging;

public sealed class OutboxRecovery(HawalekDbContext context, Func<string, IOutboxHandler?> resolveHandler, TimeProvider clock) : IOutboxRecovery
{
    public OutboxRecovery(HawalekDbContext context, IEnumerable<IOutboxHandler> handlers, TimeProvider clock)
        : this(context, kind => handlers.SingleOrDefault(value => value.Kind == kind), clock)
    {
    }

    public async Task<Result> RetryInsideTransactionAsync(Guid actorId, Guid messageId, string rowVersion, string reason, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Outbox recovery requires the authorized caller's transaction.");
        var version = new byte[8];
        if (actorId == Guid.Empty || messageId == Guid.Empty || string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000 ||
            reason.Contains('\0') || !Convert.TryFromBase64String(rowVersion ?? "", version, out var written) || written != 8)
            return Result.Failure(new(ErrorKind.Validation));
        var message = await context.Set<OutboxMessage>().SingleOrDefaultAsync(value => value.Id == messageId, cancellationToken);
        if (message is null)
            return Result.Failure(new(ErrorKind.NotFound));
        await context.Entry(message).ReloadAsync(cancellationToken);
        if (!message.RowVersion.AsSpan().SequenceEqual(version) || message.State != OutboxState.Failed || message.RecoveryAttempts >= 3 ||
            string.IsNullOrEmpty(message.ProtectedPayload) || message.LeaseId is not null)
            return Result.Failure(new(ErrorKind.Conflict));
        var handler = resolveHandler(message.Kind);
        if (handler is null)
            return Result.Failure(new(ErrorKind.Conflict));
        try
        {
            if (!await handler.CanRetryAsync(message.Id, message.ProtectedPayload, cancellationToken))
                return Result.Failure(new(ErrorKind.Conflict));
        }
        catch (Exception error) when (error is CryptographicException or FormatException or JsonException)
        {
            return Result.Failure(new(ErrorKind.Conflict));
        }
        message.State = OutboxState.Pending;
        message.Attempts = 0;
        message.RecoveryAttempts++;
        message.NextAttemptAt = clock.GetUtcNow();
        message.LeaseUntil = null;
        message.LastFailureCode = null;
        context.Add(AuditEntry.Record(actorId, "Outbox.Retry", "Outbox", message.Id, reason, clock.GetUtcNow(), "Failed", "Pending"));
        return Result.Success();
    }
}
