using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Shared.Auditing;

public static class AuditSnapshots
{
    public static IEnumerable<AuditChange> Capture<T>(DbContext context, string kind, string targetProperty, params string[] fields) where T : class
    {
        // Field lists are supplied explicitly by the owning module. This second guard fails closed.
        if (fields.Any(field => field.EndsWith("Key", StringComparison.OrdinalIgnoreCase) || new[] { "password", "token", "secret", "payload", "digest", "note", "reporter", "imagekey", "logokey", "stamp", "reason" }
            .Any(forbidden => field.Contains(forbidden, StringComparison.OrdinalIgnoreCase))))
            throw new InvalidOperationException("Sensitive fields cannot enter audit snapshots.");
        foreach (var entry in context.ChangeTracker.Entries<T>().Where(value => value.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            if (entry.State == EntityState.Modified && !fields.Any(field => entry.Property(field).IsModified))
                continue;
            var target = (Guid)(entry.Property(targetProperty).CurrentValue ?? entry.Property(targetProperty).OriginalValue)!;
            var id = (Guid)(entry.Property("Id").CurrentValue ?? entry.Property("Id").OriginalValue)!;
            var previous = new Dictionary<string, string?>();
            var current = new Dictionary<string, string?>();
            foreach (var field in fields)
            {
                var key = $"{typeof(T).Name}.{id:N}.{field}";
                if (entry.State != EntityState.Added)
                    previous.Add(key, Scalar(entry.Property(field).OriginalValue));
                if (entry.State != EntityState.Deleted)
                    current.Add(key, Scalar(entry.Property(field).CurrentValue));
            }
            yield return new(kind, target, kind + ".Admin." + entry.State, previous, current);
        }
    }

    private static string? Scalar(object? value) => value switch
    {
        null => null,
        string text => text,
        Guid id => id.ToString("N"),
        bool flag => flag ? "true" : "false",
        Enum code => code.ToString(),
        decimal number => number.ToString(CultureInfo.InvariantCulture),
        int number => number.ToString(CultureInfo.InvariantCulture),
        DateTimeOffset instant => instant.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
        _ => throw new InvalidOperationException("Only approved scalar audit values are supported.")
    };
}
