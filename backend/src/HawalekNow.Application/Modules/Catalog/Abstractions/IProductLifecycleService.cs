using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Catalog.Abstractions;

public interface IProductLifecycleService
{
    Task<Result<ProductDto>> DeleteAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken);
    Task<Result<ProductDto>> RestoreAsync(
        Guid actorId,
        Guid id,
        string rowVersion,
        CancellationToken cancellationToken);
    Task<Result<CatalogPage<ProductTrashDto>>> TrashAsync(
        Guid actorId,
        Guid storeId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
