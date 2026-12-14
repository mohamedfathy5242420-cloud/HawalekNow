using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class CatalogAnalyticsSource(HawalekDbContext context) : ICatalogAnalyticsSource
{
    public IQueryable<CatalogAnalyticsProduct> Products => context.Set<Product>().AsNoTracking()
        .Select(value => new CatalogAnalyticsProduct
        {
            Id = value.Id,
            StoreId = value.StoreId,
            Name = value.Name,
            Status = value.Status == ProductStatus.Published ? "Published" : "Draft",
            IsHidden = value.IsHidden,
            IsDeleted = value.DeletedAt != null,
            CreatedAt = value.CreatedAt
        });
}
