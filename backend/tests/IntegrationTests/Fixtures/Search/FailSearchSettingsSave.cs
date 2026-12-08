using HawalekNow.Domain.Modules.Search;
using HawalekNow.Domain.Shared.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class FailSearchSettingsSave : SaveChangesInterceptor
{
    public bool Armed { get; set; }
    public bool SawAudit { get; private set; }
    private bool failAfterSave;

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (Armed && eventData.Context!.ChangeTracker.Entries<SearchSettings>().Any(value => value.State == EntityState.Modified))
        {
            SawAudit = eventData.Context.ChangeTracker.Entries<AuditEntry>().Any(value => value.State == EntityState.Added);
            failAfterSave = true;
            Armed = false;
        }
        return ValueTask.FromResult(result);
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (failAfterSave)
        {
            failAfterSave = false;
            throw new DbUpdateException("Synthetic settings failure after SQL save.");
        }
        return ValueTask.FromResult(result);
    }
}
