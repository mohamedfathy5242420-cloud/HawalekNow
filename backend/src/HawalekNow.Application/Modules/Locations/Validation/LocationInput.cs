using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Domain.Modules.Locations;

namespace HawalekNow.Application.Modules.Locations.Validation;

public static class LocationInput
{
    public static bool Name(string value)
    {
        try
        {
            _ = LocationNames.Validate(value);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    public static bool Version(string? value) =>
        value is not null
        && Convert.TryFromBase64String(
            value,
            new byte[8],
            out var size)
        && size == 8;
    public static bool Page(int page, int pageSize) => page is >= 1 and <= 100_000 && pageSize is >= 1 and <= 100;
    public static bool Parents(LocationKind kind, Guid? governorateId, Guid? cityId) => kind switch
    {
        LocationKind.Governorate => governorateId is null && cityId is null,
        LocationKind.City => governorateId is not null && governorateId != Guid.Empty && cityId is null,
        LocationKind.Area => governorateId is not null
            && governorateId != Guid.Empty
            && cityId is not null
            && cityId != Guid.Empty,
        _ => false
    };
}
