using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductActivityChanges(HawalekDbContext context, CatalogTreeLock treeLock) : IProductActivityChanges
{
    public async Task<int> DraftIncompatibleInsideTransactionAsync(Guid storeId, Guid activityId, Guid actorId, string? reason, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null) throw new InvalidOperationException("Product activity changes require the caller's transaction.");
        if (storeId == Guid.Empty || activityId == Guid.Empty || actorId == Guid.Empty) throw new ArgumentException("Nonempty activity-change references required.");
        await treeLock.AcquireAsync(cancellationToken);
        var products = await context.Set<Product>().Where(value => value.StoreId == storeId && value.Status == ProductStatus.Published &&
            !context.Set<Category>().Any(category => category.Id == value.CategoryId && category.ActivityId == activityId)).ToListAsync(cancellationToken);
        foreach (var product in products)
        {
            product.MoveToDraft(now);
            context.Add(AuditEntry.Record(actorId, "Product.ActivityChange.Draft", "Product", product.Id, reason, now, "Published", "Draft"));
        }
        return products.Count;
    }
}
