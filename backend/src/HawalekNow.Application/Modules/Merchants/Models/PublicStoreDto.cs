
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record PublicStoreDto(
    Guid Id,
    Guid ActivityId,
    string Name,
    string? Phone,
    string? WhatsApp,
    string? Facebook,
    string? Instagram,
    string? TikTok,
    bool HasLogo);
