using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Merchants.Abstractions;

public interface IBranchService
{
    Task<Result<BranchDto>> CreateAsync(
        Guid actorId,
        Guid storeId,
        BranchWrite value,
        CancellationToken cancellationToken);
    Task<Result<BranchDto>> UpdateAsync(
        Guid actorId,
        Guid storeId,
        Guid id,
        BranchUpdateWrite value,
        CancellationToken cancellationToken);
    Task<Result<MerchantPage<BranchDto>>> OwnListAsync(
        Guid actorId,
        Guid storeId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<MerchantPage<PublicBranchDto>>> PublicListAsync(
        Guid storeId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<PublicBranchDto>> PublicAsync(Guid id, CancellationToken cancellationToken);
}
