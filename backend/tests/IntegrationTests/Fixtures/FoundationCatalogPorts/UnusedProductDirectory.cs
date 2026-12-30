using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;

using static HawalekNow.IntegrationTests.FoundationCatalogPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts;

internal sealed class UnusedProductDirectory : IPublicProductDirectory
{
    public Task<Result<CatalogPage<PublicStoreProductDto>>> StoreAsync(Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<CatalogPage<PublicProductPageDto>>> PagesAsync(int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
}
