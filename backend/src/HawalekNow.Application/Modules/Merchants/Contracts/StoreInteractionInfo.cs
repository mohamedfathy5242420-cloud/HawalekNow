namespace HawalekNow.Application.Modules.Merchants.Contracts;

public sealed record StoreInteractionInfo(Guid StoreId, Guid OwnerUserId, string Name);
