using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchProjection(HawalekDbContext context, ICatalogSearchSource catalog, IMerchantSearchSource merchants)
{
    [Hangfire.Queue("search")]
    [Hangfire.AutomaticRetry(Attempts = 5)]
    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        await using var transaction = await context.BeginAsync(cancellationToken);
        await SearchIndexLock.AcquireAsync(context, true, cancellationToken);
        var categories = (await catalog.CategoriesAsync(cancellationToken)).ToDictionary(value => value.Id);
        var places = await merchants.Places(null, null).Where(value => catalog.ActiveActivityIds.Contains(value.ActivityId)).ToArrayAsync(cancellationToken);
        var stores = places.DistinctBy(value => value.StoreId).ToDictionary(value => value.StoreId);
        var existing = await context.Set<SearchDocument>().ToDictionaryAsync(value => (value.Kind, value.SourceId), cancellationToken);
        var retained = new HashSet<(string, Guid)>();
        void Upsert(string kind, Guid id, string name, string text)
        {
            retained.Add((kind, id));
            if (existing.TryGetValue((kind, id), out var document))
                document.Update(SearchText.Normalize(name), SearchText.Normalize(text));
            else
                context.Add(SearchDocument.Create(id, kind, SearchText.Normalize(name), SearchText.Normalize(text)));
        }
        foreach (var store in stores.Values)
            Upsert("Store", store.StoreId, store.StoreName, store.StoreName);
        foreach (var category in categories.Values.Where(value => value.Eligible))
            Upsert("Category", category.Id, category.NameAr + " " + category.NameEn, category.ReferenceText);
        var offset = 0;
        while (true)
        {
            var products = await catalog.Products.OrderBy(value => value.Id).Skip(offset).Take(200).ToArrayAsync(cancellationToken);
            if (products.Length == 0)
                break;
            foreach (var product in products)
            {
                if (!stores.TryGetValue(product.StoreId, out var store) || !categories.TryGetValue(product.CategoryId, out var category) || !category.Eligible || category.ActivityId != store.ActivityId)
                    continue;
                Upsert("Product", product.Id, product.Name, SearchText.Combine(product.Name, product.Details, product.Notes, category.ReferenceText, store.StoreName));
            }
            offset += products.Length;
        }
        context.RemoveRange(existing.Where(value => !retained.Contains(value.Key)).Select(value => value.Value));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
