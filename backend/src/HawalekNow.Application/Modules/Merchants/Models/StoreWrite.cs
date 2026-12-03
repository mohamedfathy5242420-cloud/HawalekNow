
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record StoreWrite(
    string Name,
    string? Phone = null,
    string? WhatsApp = null,
    string? Facebook = null,
    string? Instagram = null,
    string? TikTok = null);
