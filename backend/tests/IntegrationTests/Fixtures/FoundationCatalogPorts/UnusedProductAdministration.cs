using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationCatalogPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts;

internal sealed class UnusedProductAdministration : IProductAdministration
{
    public Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, AdminProductCreateWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, AdminProductUpdateWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingRemoveWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> ModerateAsync(Guid actorId, Guid id, ProductAdminAction action, AdminProductVersionWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> UploadImageAsync(Guid actorId, Guid id, string rowVersion, Stream input, string reason, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> RemoveImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> SelectPrimaryImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> ReadAsync(Guid actorId, Guid id, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<CatalogPage<ProductDto>>> ListAsync(Guid actorId, Guid storeId, bool? trash, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<CatalogPage<ProductAuditDto>>> AuditAsync(Guid actorId, Guid id, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<byte[]>> ReadImageAsync(Guid actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken) => throw Unused();
}
