using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Catalog.Abstractions;

// Lists only products whose public detail page is currently available.
public interface IPublicProductDirectory
{
    Task<Result<CatalogPage<PublicStoreProductDto>>> StoreAsync(Guid storeId, int page, int pageSize, CancellationToken cancellationToken);
    Task<Result<CatalogPage<PublicProductPageDto>>> PagesAsync(int page, int pageSize, CancellationToken cancellationToken);
}
