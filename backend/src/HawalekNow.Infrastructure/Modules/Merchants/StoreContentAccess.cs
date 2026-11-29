using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class StoreContentAccess(HawalekDbContext context, MerchantStoreAccess access) : IStoreContentAccess
{
    public async Task<Result<StoreContentAccessInfo>> OwnerAsync(Guid actorId, Guid storeId, bool mutation, CancellationToken cancellationToken)
    {
        if (mutation) RequireTransaction();
        var owned = await access.OwnStoreAsync(actorId, storeId, mutation, cancellationToken);
        if (!owned.IsSuccess) return Result<StoreContentAccessInfo>.Failure(owned.Error!);
        var store = owned.Value;
        return Result<StoreContentAccessInfo>.Success(new(store.Id, actorId, store.ActivityId, store.CanOwnerEdit, await access.PublicAsync(store, cancellationToken)));
    }

    public Task<bool> BranchBelongsInsideTransactionAsync(Guid storeId, Guid branchId, CancellationToken cancellationToken)
    {
        RequireTransaction();
        return context.Set<MerchantBranch>().AsNoTracking().AnyAsync(value => value.Id == branchId && value.StoreId == storeId && value.PublicFixedAddressConfirmed, cancellationToken);
    }
    private void RequireTransaction()
    {
        if (context.Database.CurrentTransaction is null) throw new InvalidOperationException("Store content mutation requires the caller's transaction.");
    }
}
