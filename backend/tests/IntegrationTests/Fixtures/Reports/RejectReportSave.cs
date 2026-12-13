using HawalekNow.Domain.Modules.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Reports;

public sealed class RejectReportSave : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
        InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context!.ChangeTracker.Entries<Report>().Any(value => value.State is EntityState.Added or EntityState.Modified))
            throw new DbUpdateException("Injected report transaction failure.");
        return ValueTask.FromResult(result);
    }
}
