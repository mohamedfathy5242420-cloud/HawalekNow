using System.Collections.Immutable;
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

    public async Task<Result<StoreContentAccessInfo>> AdminAsync(Guid actorId, Guid storeId, bool mutation, CancellationToken cancellationToken)
    {
        if (mutation) RequireTransaction();
        var result = await access.AdminStoreAsync(actorId, storeId, mutation, cancellationToken);
        if (!result.IsSuccess) return Result<StoreContentAccessInfo>.Failure(result.Error!);
        var store = result.Value;
        var ownerId = await context.Set<MerchantAccount>().AsNoTracking().Where(value => value.Id == store.MerchantAccountId).Select(value => value.UserId).SingleAsync(cancellationToken);
        return Result<StoreContentAccessInfo>.Success(new(store.Id, ownerId, store.ActivityId, true, await access.PublicAsync(store, cancellationToken)));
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

    public async Task<PublicStoreContentInfo?> PublicAsync(Guid storeId, IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken)
    {
        var store = await context.Set<Store>().AsNoTracking().SingleOrDefaultAsync(value => value.Id == storeId, cancellationToken);
        if (store is null || !await access.PublicAsync(store, cancellationToken)) return null;
        var rows = await context.Set<MerchantBranch>().AsNoTracking().Where(value => value.StoreId == storeId && branchIds.Contains(value.Id) && value.PublicFixedAddressConfirmed)
            .Select(value => value.Id).ToArrayAsync(cancellationToken);
        return new(store.Id, store.ActivityId, rows.ToImmutableArray());
    }
}
