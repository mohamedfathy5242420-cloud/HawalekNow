using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationCatalogPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts;

internal sealed class UnusedProductDrafts : IProductService
{
    public Task<Result<CatalogPage<ProductListItemDto>>> ListAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, ProductCreateWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, ProductUpdateWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> OwnAsync(Guid actorId, Guid id, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> PublishAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingRemoveWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<PublicProductDto>> PublicAsync(Guid id, CancellationToken cancellationToken) => throw Unused();
}
