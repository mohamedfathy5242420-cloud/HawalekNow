using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Catalog.Abstractions;

public interface IProductService
{
    Task<Result<ProductDto>> CreateAsync(
        Guid actorId,
        Guid storeId,
        ProductCreateWrite value,
        CancellationToken cancellationToken);
    Task<Result<ProductDto>> UpdateAsync(
        Guid actorId,
        Guid id,
        ProductUpdateWrite value,
        CancellationToken cancellationToken);
    Task<Result<ProductDto>> OwnAsync(Guid actorId, Guid id, CancellationToken cancellationToken);
    Task<Result<CatalogPage<ProductListItemDto>>> ListAsync(
        Guid actorId,
        Guid storeId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<ProductDto>> SaveListingAsync(
        Guid actorId,
        Guid id,
        Guid branchId,
        ProductListingWrite value,
        CancellationToken cancellationToken);
    Task<Result<ProductDto>> PublishAsync(
        Guid actorId,
        Guid id,
        string rowVersion,
        CancellationToken cancellationToken);
    Task<Result<ProductDto>> RemoveListingAsync(
        Guid actorId,
        Guid id,
        Guid branchId,
        ProductListingRemoveWrite value,
        CancellationToken cancellationToken);
    Task<Result<PublicProductDto>> PublicAsync(Guid id, CancellationToken cancellationToken);
}
