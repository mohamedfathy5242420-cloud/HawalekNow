using HawalekNow.Infrastructure.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Shared.Operations;

public sealed class OutboxAuditChanges : IAuditChangeSource
{
    public IEnumerable<AuditChange> Capture(DbContext context)
    {
        var recovering = context.ChangeTracker.Entries<OutboxMessage>()
            .Where(value => value.State == EntityState.Modified && value.Property(message => message.RecoveryAttempts).IsModified)
            .Select(value => value.Entity.Id).ToHashSet();
        return AuditSnapshots.Capture<OutboxMessage>(context, "Outbox", "Id", "State", "Attempts", "RecoveryAttempts")
            .Where(value => recovering.Contains(value.TargetId));
    }
}
