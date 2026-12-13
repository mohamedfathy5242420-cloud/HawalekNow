using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class StoreInteractions(HawalekDbContext context, StoreService stores) : IStoreInteractions
{
    public async Task<StoreInteractionInfo?> PublicPickupPointStoreAsync(Guid pickupPointId, CancellationToken cancellationToken)
    {
        var storeId = await context.Set<MerchantBranch>().AsNoTracking()
            .Where(value => value.Id == pickupPointId && value.Kind == MerchantPlaceKind.PickupPoint && value.PublicFixedAddressConfirmed)
            .Select(value => (Guid?)value.StoreId).SingleOrDefaultAsync(cancellationToken);
        return storeId is null ? null : await PublicAsync(storeId.Value, cancellationToken);
    }

    public async Task<StoreInteractionInfo?> PublicAsync(Guid storeId, CancellationToken cancellationToken)
    {
        var result = await stores.PublicAsync(storeId, cancellationToken);
        if (!result.IsSuccess)
            return null;
        var ownerId = await context.Set<Store>().AsNoTracking().Where(value => value.Id == storeId)
            .Join(context.Set<MerchantAccount>(), store => store.MerchantAccountId, account => account.Id, (store, account) => (Guid?)account.UserId)
            .SingleOrDefaultAsync(cancellationToken);
        return ownerId is null ? null : new(storeId, ownerId.Value, result.Value.Name);
    }
}
