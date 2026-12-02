using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Merchants.Abstractions;

public interface IActivityChangeService
{
    Task<Result<ActivityChangeDto>> RequestAsync(
        Guid actorId,
        Guid storeId,
        ActivityChangeWrite value,
        CancellationToken cancellationToken);
    Task<Result<ActivityChangeDto>> ReviewAsync(
        Guid actorId,
        Guid id,
        bool approve,
        ActivityChangeReviewWrite value,
        CancellationToken cancellationToken);
    Task<Result<MerchantPage<ActivityChangeDto>>> OwnListAsync(
        Guid actorId,
        Guid storeId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<MerchantPage<ActivityChangeDto>>> AdminListAsync(
        Guid actorId,
        string? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
