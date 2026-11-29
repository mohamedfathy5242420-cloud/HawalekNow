using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Merchants.Contracts;

public sealed record StoreContentAccessInfo(Guid StoreId, Guid OwnerUserId, Guid ActivityId, bool CanEdit, bool CanPublish);

// Merchants owns live store/account eligibility. Mutations join the caller's outer transaction.
public interface IStoreContentAccess
{
    Task<Result<StoreContentAccessInfo>> OwnerAsync(Guid actorId, Guid storeId, bool mutation, CancellationToken cancellationToken);
    Task<bool> BranchBelongsInsideTransactionAsync(Guid storeId, Guid branchId, CancellationToken cancellationToken);
}
