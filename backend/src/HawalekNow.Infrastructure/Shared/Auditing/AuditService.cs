using System.Collections.Immutable;
using System.Text.Json;
using HawalekNow.Application.Shared.Auditing;
using HawalekNow.Domain.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Shared.Auditing;

public sealed class AuditService(IEnumerable<IAuditChangeSource> sources, AuditContext actor, TimeProvider clock)
{
    public void Capture(DbContext context)
    {
        context.ChangeTracker.DetectChanges();
        var changes = sources.DistinctBy(source => source.GetType()).SelectMany(source => source.Capture(context)).ToArray();
        foreach (var group in changes.GroupBy(value => (value.TargetKind, value.TargetId)))
        {
            var entries = context.ChangeTracker.Entries<AuditEntry>()
                .Where(value => value.State == EntityState.Added && value.Entity.TargetKind == group.Key.TargetKind && value.Entity.TargetId == group.Key.TargetId)
                .Select(value => value.Entity).ToList();
            if (entries.Count == 0 && actor.AdminId is { } admin)
            {
                var entry = AuditEntry.Record(admin, group.First().Operation, group.Key.TargetKind, group.Key.TargetId, null, clock.GetUtcNow());
                context.Add(entry);
                entries.Add(entry);
            }
            var previous = group.SelectMany(value => value.Previous).ToDictionary(value => value.Key, value => value.Value);
            var current = group.SelectMany(value => value.Current).ToDictionary(value => value.Key, value => value.Value);
            foreach (var entry in entries)
                entry.AttachApprovedValues(JsonSerializer.Serialize(previous), JsonSerializer.Serialize(current));
        }
    }

    public static IReadOnlyDictionary<string, string?>? ReadValues(string? json) => json is null ? null :
        JsonSerializer.Deserialize<ImmutableDictionary<string, string?>>(json);
}
