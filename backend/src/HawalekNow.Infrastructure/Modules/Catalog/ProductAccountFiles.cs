using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductAccountFiles(HawalekDbContext context, StoredImageDeletionIntents files, TimeProvider clock) : IProductAccountFiles
{
    public async Task<int> QueueBeforeStorePurgeInsideTransactionAsync(Guid ownerId, IReadOnlyCollection<Guid> storeIds, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null) throw new InvalidOperationException("Account content cleanup requires the caller's transaction.");
        if (ownerId == Guid.Empty || storeIds.Any(value => value == Guid.Empty)) throw new ArgumentException("Owned purge references are required.");
        var products = await context.Set<Product>().IgnoreQueryFilters().AsNoTracking().Include(value => value.Images).Where(value => storeIds.Contains(value.StoreId)).ToListAsync(cancellationToken);
        foreach (var key in products.SelectMany(value => value.Images).SelectMany(value => new[] { value.DisplayKey, value.ThumbnailKey }).Distinct(StringComparer.Ordinal)) files.Add(key, ownerId);
        var now = clock.GetUtcNow();
        foreach (var product in products) context.Add(AuditEntry.Record(ownerId, "Product.AccountPurge", "Product", product.Id, null, now, product.DeletedAt is null ? product.Status.ToString() : "Trash", "AccountPurged"));
        return products.Count;
    }
}
