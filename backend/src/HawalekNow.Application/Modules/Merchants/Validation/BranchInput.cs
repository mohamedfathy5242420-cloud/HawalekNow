using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Validation;

public static class BranchInput
{
    public static bool Details(BranchWrite? value) => Normalize(value, out _);
    public static bool Normalize(BranchWrite? value, out BranchDetails? details)
    {
        details = null;
        return value is not null
            && HoursInput.Normalize(
            value.Hours,
            out _)
            && BranchDetails.TryCreate(
            value.Kind,
            value.Name,
            value.Address,
            value.GovernorateId,
            value.CityId,
            value.AreaId,
            value.Latitude,
            value.Longitude,
            value.Phone,
            value.WhatsApp,
            value.PublicFixedAddressConfirmed,
            out details);
    }
}
