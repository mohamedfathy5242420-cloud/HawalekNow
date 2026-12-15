using System.Globalization;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Geography;
using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public static class MerchantAuditDetails
{
    public static IEnumerable<AuditChange> Capture(DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries<Store>().Where(value => value.State is EntityState.Added or EntityState.Deleted ||
            value.State == EntityState.Modified && value.Property(store => store.LogoKey).IsModified))
        {
            var key = $"Store.{entry.Entity.Id:N}.HasLogo";
            yield return new("Store", entry.Entity.Id, "Store.Admin." + entry.State,
                entry.State == EntityState.Added ? new Dictionary<string, string?>() : new Dictionary<string, string?> { [key] = entry.Property(value => value.LogoKey).OriginalValue is null ? "false" : "true" },
                entry.State == EntityState.Deleted ? new Dictionary<string, string?>() : new Dictionary<string, string?> { [key] = entry.Entity.LogoKey is null ? "false" : "true" });
        }
        foreach (var entry in context.ChangeTracker.Entries<MerchantBranch>().Where(value => value.State is EntityState.Added or EntityState.Deleted ||
            value.State == EntityState.Modified && (value.Property(branch => branch.Hours).IsModified || value.Property(branch => branch.Position).IsModified)))
        {
            yield return new("MerchantBranch", entry.Entity.Id, "MerchantBranch.Admin." + entry.State,
                entry.State == EntityState.Added ? new Dictionary<string, string?>() : Values(entry.Entity.Id, entry.Property(value => value.Position).OriginalValue, entry.Property(value => value.Hours).OriginalValue),
                entry.State == EntityState.Deleted ? new Dictionary<string, string?>() : Values(entry.Entity.Id, entry.Entity.Position, entry.Entity.Hours));
        }
    }

    private static Dictionary<string, string?> Values(Guid id, GeoPoint position, WeeklyHours hours)
    {
        var prefix = $"MerchantBranch.{id:N}.";
        var values = new Dictionary<string, string?>
        {
            [prefix + "Latitude"] = position.Latitude.ToString("R", CultureInfo.InvariantCulture),
            [prefix + "Longitude"] = position.Longitude.ToString("R", CultureInfo.InvariantCulture)
        };
        foreach (var day in hours.Days)
        {
            values[prefix + $"Hours.{day.Day}.Closed"] = day.Closed ? "true" : "false";
            for (var index = 0; index < day.Periods.Length; index++)
            {
                var period = day.Periods[index];
                values[prefix + $"Hours.{day.Day}.{index}.Opens"] = period.Opens.ToString("HH:mm", CultureInfo.InvariantCulture);
                values[prefix + $"Hours.{day.Day}.{index}.Closes"] = period.Closes.ToString("HH:mm", CultureInfo.InvariantCulture);
                values[prefix + $"Hours.{day.Day}.{index}.ClosesNextDay"] = period.ClosesNextDay ? "true" : "false";
            }
        }
        return values;
    }
}
