
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record AdminStoreDto(
    StoreDto Store,
    Guid OwnerUserId,
    string MerchantStatus,
    bool OwnerActive,
    bool EmailConfirmed);
