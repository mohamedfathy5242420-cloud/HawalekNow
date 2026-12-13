using HawalekNow.Domain.Modules.Favorites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Analytics;

public sealed class RejectFavoriteCommit : SaveChangesInterceptor
{
    public int ActualSaves { get; private set; }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context!.ChangeTracker.Entries<ProductFavorite>().Any())
        {
            ActualSaves++;
            throw new DbUpdateException("Injected failure after actual favorite and analytics SQL saves.");
        }
        return ValueTask.FromResult(result);
    }
}
