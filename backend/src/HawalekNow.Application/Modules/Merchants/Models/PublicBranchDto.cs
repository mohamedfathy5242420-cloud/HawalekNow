using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record PublicBranchDto(
    Guid Id,
    Guid StoreId,
    string Kind,
    string Name,
    string Address,
    Guid GovernorateId,
    Guid CityId,
    Guid AreaId,
    double Latitude,
    double Longitude,
    string? Phone,
    string? WhatsApp,
    System.Collections.Immutable.ImmutableArray<WorkingDayWrite> Hours,
    OpeningState Opening);
