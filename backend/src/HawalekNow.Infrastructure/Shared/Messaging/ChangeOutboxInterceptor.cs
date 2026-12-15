using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using HawalekNow.Application.Shared.Diagnostics;

namespace HawalekNow.Infrastructure.Shared.Messaging;

public sealed class ChangeOutboxInterceptor(IEnumerable<IOutboxChangeSource> sources, PayloadProtection protection, TimeProvider clock,
    CorrelationContext? correlation = null) : SaveChangesInterceptor
{
    private void Capture(DbContext? context)
    {
        if (context is null)
            return;
        context.ChangeTracker.DetectChanges();
        var intents = sources.Select(source => source.Capture(context)).OfType<OutboxIntent>().DistinctBy(value => value.Kind).ToArray();
        foreach (var intent in intents)
        {
            // Added before EF's implicit transaction (or inside the caller's explicit transaction).
            // A failed save cannot commit the source without this intent.
            if (context.ChangeTracker.Entries<OutboxMessage>().Any(entry => entry.State == EntityState.Added && entry.Entity.Kind == intent.Kind))
                continue;
            var now = clock.GetUtcNow();
            context.Add(new OutboxMessage
            {
                Kind = intent.Kind,
                ProtectedPayload = protection.Protect(intent.Kind, intent.Payload),
                CreatedAt = now,
                NextAttemptAt = now,
                CorrelationId = CorrelationContext.IsValid(correlation?.Id) ? correlation!.Id : null
            });
        }
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Capture(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Capture(eventData.Context);
        return ValueTask.FromResult(result);
    }
}
