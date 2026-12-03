using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.AdminLocations;

public sealed record AdminLocationsQuery(
    LocationKind Kind,
    Guid? GovernorateId = null,
    Guid? CityId = null,
    int Page = 1,
    int PageSize = 30)
    : IRequest<Result<LocationPage<LocationAdminDto>>>;
