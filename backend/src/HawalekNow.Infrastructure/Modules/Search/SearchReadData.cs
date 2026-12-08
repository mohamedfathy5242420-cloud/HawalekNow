using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed record SearchReadData(
    IReadOnlyList<CatalogSearchCategory> Categories,
    IQueryable<SearchMatch> Matches,
    IQueryable<SearchPlaceSnapshot> Places,
    IQueryable<ProductSearchCandidate> Products,
    IQueryable<ProductSearchCandidate> LocalProducts);
