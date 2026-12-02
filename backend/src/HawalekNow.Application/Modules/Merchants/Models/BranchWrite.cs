
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record BranchWrite(
    string Kind,
    string Name,
    string Address,
    Guid GovernorateId,
    Guid CityId,
    Guid AreaId,
    double? Latitude,
    double? Longitude,
    bool PublicFixedAddressConfirmed,
    string? Phone = null,
    string? WhatsApp = null,
    IReadOnlyList<WorkingDayWrite>? Hours = null);
