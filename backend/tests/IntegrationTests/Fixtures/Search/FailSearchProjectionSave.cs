using HawalekNow.Domain.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class FailSearchProjectionSave : SaveChangesInterceptor
{
    public bool Armed { get; set; }
    private bool failAfterSave;

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (Armed && eventData.Context!.ChangeTracker.Entries<SearchDocument>().Any(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            Armed = false;
            failAfterSave = true;
        }
        return ValueTask.FromResult(result);
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (failAfterSave)
        {
            failAfterSave = false;
            throw new DbUpdateException("Synthetic projection write failure after SQL SaveChanges.");
        }
        return ValueTask.FromResult(result);
    }
}
