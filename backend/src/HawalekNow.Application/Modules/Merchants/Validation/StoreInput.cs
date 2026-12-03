using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Validation;

public static class StoreInput
{
    public static bool Details(StoreWrite? value) => Normalize(value, out _);
    public static bool Normalize(StoreWrite? value, out StoreDetails? details)
    {
        details = null;
        return value is not null
            && StoreDetails.TryCreate(
            value.Name,
            value.Phone,
            value.WhatsApp,
            value.Facebook,
            value.Instagram,
            value.TikTok,
            out details);
    }
}
