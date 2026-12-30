using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class CatalogSearchSource(HawalekDbContext context) : ICatalogSearchSource
{
    public IQueryable<Guid> ActiveActivityIds => context.Set<Activity>().AsNoTracking().Where(value => value.IsActive).Select(value => value.Id);
    public IQueryable<CatalogSearchProduct> Products => context.Set<Product>().AsNoTracking()
        .Where(value => value.Status == ProductStatus.Published && value.DeletedAt == null && !value.IsHidden && value.CategoryId != null &&
            value.Images.Count >= 1 && value.Images.Count <= 5 && value.Images.Count(image => image.IsPrimary) == 1 &&
            context.Set<ProductListing>().Any(listing => listing.ProductId == value.Id))
        .Join(context.Set<Category>().AsNoTracking(), value => value.CategoryId, category => (Guid?)category.Id,
            (value, category) => new CatalogSearchProduct { Id = value.Id, StoreId = value.StoreId, CategoryId = value.CategoryId!.Value, ActivityId = category.ActivityId, Name = value.Name, Details = value.Details, Notes = value.Notes, LastUpdatedAt = value.LastUpdatedAt, PrimaryImageId = value.Images.Where(image => image.IsPrimary).Select(image => image.Id).FirstOrDefault() });

    public IQueryable<CatalogSearchListing> Listings => context.Set<ProductListing>().AsNoTracking()
        .Select(value => new CatalogSearchListing { Id = value.Id, ProductId = value.ProductId, StoreId = value.StoreId, BranchId = value.BranchId, Price = value.Price, Availability = (int)value.Availability, LastUpdatedAt = value.LastUpdatedAt });

    public async Task<IReadOnlyList<CatalogSearchCategory>> CategoriesAsync(CancellationToken cancellationToken)
    {
        var categories = await context.Set<Category>().AsNoTracking().ToDictionaryAsync(value => value.Id, cancellationToken);
        var activities = await context.Set<Activity>().AsNoTracking().ToDictionaryAsync(value => value.Id, cancellationToken);
        var result = new List<CatalogSearchCategory>();
        foreach (var category in categories.Values)
        {
            var eligible = activities.TryGetValue(category.ActivityId, out var activity) && activity.IsActive;
            var text = new List<string> { activity?.NameAr ?? "", activity?.NameEn ?? "" };
            var seen = new HashSet<Guid>();
            Guid? current = category.Id;
            while (current is { } id)
            {
                if (!seen.Add(id) || !categories.TryGetValue(id, out var ancestor) || ancestor.ActivityId != category.ActivityId)
                {
                    eligible = false;
                    break;
                }
                eligible &= ancestor.IsActive;
                text.Add(ancestor.NameAr);
                text.Add(ancestor.NameEn);
                current = ancestor.ParentId;
            }
            result.Add(new(category.Id, category.ActivityId, category.ParentId, category.NameAr, category.NameEn, string.Join(' ', text), eligible, seen.ToArray()));
        }
        return result;
    }
}
