namespace HawalekNow.Application.Modules.Catalog.Contracts;

public interface ICatalogSearchSource
{
    IQueryable<CatalogSearchProduct> Products { get; }
    IQueryable<CatalogSearchListing> Listings { get; }
    IQueryable<Guid> ActiveActivityIds { get; }
    Task<IReadOnlyList<CatalogSearchCategory>> CategoriesAsync(CancellationToken cancellationToken);
}
