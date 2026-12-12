namespace HawalekNow.Application.Modules.Merchants.Contracts;

public interface IStoreInteractions
{
    Task<StoreInteractionInfo?> PublicAsync(Guid storeId, CancellationToken cancellationToken);
}
