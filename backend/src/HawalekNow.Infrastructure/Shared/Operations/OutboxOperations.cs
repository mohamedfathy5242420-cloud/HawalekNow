using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Operations;
using HawalekNow.Application.Shared.Operations.Validation;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Shared.Operations;

public sealed class OutboxOperations(HawalekDbContext context, IEnumerable<OutboxHandlerRegistration> handlers) : IOutboxOperations
{
    public async Task<IReadOnlyDictionary<string, long>> CountsAsync(CancellationToken cancellationToken)
    {
        var counts = await context.Set<OutboxMessage>().AsNoTracking().GroupBy(value => value.State)
            .Select(group => new { State = group.Key, Count = group.LongCount() }).ToArrayAsync(cancellationToken);
        var result = Enum.GetValues<OutboxState>().ToDictionary(value => value.ToString(),
            value => counts.SingleOrDefault(count => count.State == value)?.Count ?? 0);
        var unknown = counts.Where(value => !Enum.IsDefined(value.State)).Sum(value => value.Count);
        if (unknown > 0)
            result["Unknown"] = unknown;
        return result;
    }

    public async Task<OutboxOperationalPage> PageAsync(string? state, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (!OperationalInput.State(state) || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            throw new ArgumentException("Invalid operational page.");
        var source = context.Set<OutboxMessage>().AsNoTracking();
        if (state is not null)
        {
            var parsed = Enum.Parse<OutboxState>(state);
            source = source.Where(value => value.State == parsed);
        }
        var total = await source.LongCountAsync(cancellationToken);
        // Project only operator metadata. Neither payload nor subject identity is loaded by this query.
        var rows = await source.OrderByDescending(value => value.CreatedAt).ThenBy(value => value.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).Select(value => new
            {
                value.Id,
                value.Kind,
                value.State,
                value.Attempts,
                value.RecoveryAttempts,
                value.CreatedAt,
                value.NextAttemptAt,
                value.LeaseUntil,
                value.LastFailureCode,
                value.RowVersion
            }).ToArrayAsync(cancellationToken);
        var known = handlers.ToDictionary(value => value.Kind, StringComparer.Ordinal);
        var items = rows.Select(value =>
        {
            var registered = known.TryGetValue(value.Kind, out var metadata);
            return new OutboxOperationalDto(value.Id, registered ? value.Kind : "unsupported",
                Enum.IsDefined(value.State) ? value.State.ToString() : "Unknown", value.Attempts, value.RecoveryAttempts,
                value.CreatedAt, value.NextAttemptAt, value.LeaseUntil, SafeFailure(value.LastFailureCode),
                Convert.ToBase64String(value.RowVersion), metadata?.SupportsRecovery ?? false);
        }).ToArray();
        return new(items, page, pageSize, total);
    }

    private static string? SafeFailure(string? value) => value switch
    {
        null => null,
        "message.invalid" or "delivery.failed" or "delivery.exhausted" => value,
        _ => "delivery.unknown"
    };
}
