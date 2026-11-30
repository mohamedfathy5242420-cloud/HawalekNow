using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class StoreContentMaintenance(HawalekDbContext context, IAccountAccess accounts) : IStoreContentMaintenance
{
    public async Task<Guid?> LockOwnerInsideTransactionAsync(Guid storeId, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null) throw new InvalidOperationException("Content maintenance requires the caller's transaction.");
        var ownerId = await (from store in context.Set<Store>().AsNoTracking()
                             join merchant in context.Set<MerchantAccount>().AsNoTracking() on store.MerchantAccountId equals merchant.Id
                             where store.Id == storeId
                             select (Guid?)merchant.UserId).SingleOrDefaultAsync(cancellationToken);
        if (ownerId is null) return null;
        var owner = await accounts.FindForMutationAsync(ownerId.Value, cancellationToken);
        if (owner is null) return null;
        if (owner.AccountType != "Merchant") throw new InvalidOperationException("A store must retain a merchant owner.");
        return owner.Id;
    }
}
