
namespace HawalekNow.Application.Modules.Locations.Models;

public sealed record LocationWrite(
    string NameAr,
    string NameEn,
    bool IsActive,
    Guid? GovernorateId = null,
    Guid? CityId = null,
    string? RowVersion = null);
