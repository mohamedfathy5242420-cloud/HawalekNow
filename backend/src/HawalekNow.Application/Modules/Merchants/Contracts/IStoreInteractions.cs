namespace HawalekNow.Application.Modules.Merchants.Contracts;

public interface IStoreInteractions
{
    Task<StoreInteractionInfo?> PublicPickupPointStoreAsync(Guid pickupPointId, CancellationToken cancellationToken);
    Task<StoreInteractionInfo?> PublicAsync(Guid storeId, CancellationToken cancellationToken);
}
