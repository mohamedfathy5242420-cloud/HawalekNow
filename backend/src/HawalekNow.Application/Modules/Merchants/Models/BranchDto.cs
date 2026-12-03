using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record BranchDto(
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
    string? EffectivePhone,
    string? EffectiveWhatsApp,
    bool PublicFixedAddressConfirmed,
    string RowVersion,
    System.Collections.Immutable.ImmutableArray<WorkingDayWrite> Hours,
    OpeningState Opening);
