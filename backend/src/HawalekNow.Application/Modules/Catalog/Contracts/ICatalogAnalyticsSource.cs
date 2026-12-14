namespace HawalekNow.Application.Modules.Catalog.Contracts;

// Read-only primitive facts, composed in the shared SQL unit of work after owner authorization.
public interface ICatalogAnalyticsSource
{
    IQueryable<CatalogAnalyticsProduct> Products { get; }
}
