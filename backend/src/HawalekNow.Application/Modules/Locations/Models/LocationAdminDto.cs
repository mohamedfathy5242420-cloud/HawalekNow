
namespace HawalekNow.Application.Modules.Locations.Models;

public sealed record LocationAdminDto(
    Guid Id,
    string NameAr,
    string NameEn,
    bool IsActive,
    Guid? GovernorateId,
    Guid? CityId,
    string RowVersion);
