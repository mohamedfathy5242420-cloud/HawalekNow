
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record StoreDto(
    Guid Id,
    Guid MerchantAccountId,
    Guid ActivityId,
    string Name,
    string? Phone,
    string? WhatsApp,
    string? Facebook,
    string? Instagram,
    string? TikTok,
    bool HasLogo,
    string RowVersion,
    bool IsHidden,
    bool IsSuspended,
    string? VisibilityReason,
    string? SuspensionReason,
    bool CanOwnerEdit);
