using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Merchants.Abstractions;

public interface IStoreAdministration
{
    Task<Result<AdminStoreDto>> ReadAsync(Guid actorId, Guid id, CancellationToken cancellationToken);
    Task<Result<MerchantPage<AdminStoreDto>>> ListAsync(
        Guid actorId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<StoreDto>> UpdateAsync(
        Guid actorId,
        Guid id,
        AdminStoreUpdateWrite value,
        CancellationToken cancellationToken);
    Task<Result<StoreDto>> ModerateAsync(
        Guid actorId,
        Guid id,
        StoreAdministrationAction action,
        StoreModerationWrite value,
        CancellationToken cancellationToken);
    Task<Result<StoreDto>> ChangeLogoAsync(
        Guid actorId,
        Guid id,
        string rowVersion,
        Stream? content,
        string reason,
        CancellationToken cancellationToken);
    Task<Result<byte[]>> ReadLogoAsync(Guid actorId, Guid id, CancellationToken cancellationToken);
    Task<Result<MerchantPage<BranchDto>>> BranchesAsync(
        Guid actorId,
        Guid storeId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<BranchDto>> UpdateBranchAsync(
        Guid actorId,
        Guid storeId,
        Guid id,
        AdminBranchUpdateWrite value,
        CancellationToken cancellationToken);
    Task<Result<MerchantPage<MerchantAuditDto>>> AuditAsync(
        Guid actorId,
        Guid id,
        bool branch,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
