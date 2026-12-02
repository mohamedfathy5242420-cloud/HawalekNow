using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Catalog.Abstractions;

public interface IProductImageService
{
    Task<Result<ProductDto>> UploadAsync(
        Guid actorId,
        Guid id,
        string rowVersion,
        Stream input,
        CancellationToken cancellationToken);
    Task<Result<ProductDto>> RemoveAsync(
        Guid actorId,
        Guid id,
        Guid imageId,
        string rowVersion,
        CancellationToken cancellationToken);
    Task<Result<ProductDto>> SelectPrimaryAsync(
        Guid actorId,
        Guid id,
        Guid imageId,
        string rowVersion,
        CancellationToken cancellationToken);
    Task<Result<byte[]>> ReadAsync(
        Guid? actorId,
        Guid id,
        Guid imageId,
        string variant,
        CancellationToken cancellationToken);
}
