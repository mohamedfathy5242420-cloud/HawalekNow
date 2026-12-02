using System.Net;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ProductActivityIntegration;

internal sealed class FailAfterCombinedSave(Guid storeId, Guid productId, Guid requestId, Guid target) : SaveChangesInterceptor
{
    public bool SawAll { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        if (!await context.Set<StoreActivityChange>().AsNoTracking().AnyAsync(value => value.Id == requestId && value.Status == ActivityChangeStatus.Approved, cancellationToken))
            return result;
        SawAll = context.Database.CurrentTransaction is not null && await context.Set<Store>().AsNoTracking().AnyAsync(value => value.Id == storeId && value.ActivityId == target, cancellationToken) && await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == productId && value.Status == ProductStatus.Draft, cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == productId && value.Operation == "Product.ActivityChange.Draft", cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == storeId && value.Operation == "Store.ActivityChange.Approve", cancellationToken);
        throw new IOException("Test-only failure after all combined activity changes saved.");
    }
}
