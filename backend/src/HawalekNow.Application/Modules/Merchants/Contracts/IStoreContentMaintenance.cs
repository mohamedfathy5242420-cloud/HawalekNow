namespace HawalekNow.Application.Modules.Merchants.Contracts;

// Maintenance must also work while the owner's Identity is soft-deleted. No authorization to publish/edit.
// The caller owns the SQL transaction; this joins the same Identity state lock used by normal mutations.
public interface IStoreContentMaintenance
{
    Task<Guid?> LockOwnerInsideTransactionAsync(Guid storeId, CancellationToken cancellationToken);
}
