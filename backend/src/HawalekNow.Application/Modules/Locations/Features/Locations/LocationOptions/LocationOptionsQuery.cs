using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.LocationOptions;

public sealed record LocationOptionsQuery(
    LocationKind Kind,
    Guid? GovernorateId = null,
    Guid? CityId = null,
    string Language = "ar",
    int Page = 1,
    int PageSize = 30)
    : IRequest<Result<LocationPage<LocationOption>>>;
