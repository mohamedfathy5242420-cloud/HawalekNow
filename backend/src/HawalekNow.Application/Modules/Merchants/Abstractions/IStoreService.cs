using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Merchants.Abstractions;

public interface IStoreService
{
    Task<Result<StoreDto>> CreateAsync(Guid actorId, StoreCreateWrite value, CancellationToken cancellationToken);
    Task<Result<StoreDto>> UpdateAsync(
        Guid actorId,
        Guid id,
        StoreUpdateWrite value,
        CancellationToken cancellationToken);
    Task<Result<StoreDto>> OwnAsync(Guid actorId, CancellationToken cancellationToken);
    Task<Result<PublicStoreDto>> PublicAsync(Guid id, CancellationToken cancellationToken);
    Task<Result<StoreDto>> ChangeLogoAsync(
        Guid actorId,
        Guid id,
        string rowVersion,
        Stream? content,
        CancellationToken cancellationToken);
    Task<Result<byte[]>> ReadLogoAsync(Guid? actorId, Guid id, CancellationToken cancellationToken);
}
