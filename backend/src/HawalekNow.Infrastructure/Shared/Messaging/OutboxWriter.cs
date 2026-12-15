using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Application.Shared.Diagnostics;

namespace HawalekNow.Infrastructure.Shared.Messaging;

public sealed class OutboxWriter(HawalekDbContext context, TimeProvider clock, CorrelationContext? correlation = null)
{
    public Guid Add(string kind, string protectedPayload, Guid? subjectId = null, Guid? intentId = null)
    {
        if (context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Outbox intent requires the owning SQL transaction.");
        var message = new OutboxMessage
        {
            Id = intentId ?? Guid.CreateVersion7(),
            Kind = kind,
            ProtectedPayload = protectedPayload,
            SubjectId = subjectId,
            CorrelationId = CorrelationContext.IsValid(correlation?.Id) ? correlation!.Id : null,
            CreatedAt = clock.GetUtcNow(),
            NextAttemptAt = clock.GetUtcNow()
        };
        if (message.Id == Guid.Empty)
            throw new ArgumentException("A nonempty intent identity is required.", nameof(intentId));
        context.Add(message);
        return message.Id;
    }
}
