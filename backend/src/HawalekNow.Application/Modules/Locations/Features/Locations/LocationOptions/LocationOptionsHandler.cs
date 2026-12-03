using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.LocationOptions;

public sealed class LocationOptionsHandler(ILocationQueries service)
    : IRequestHandler<LocationOptionsQuery, Result<LocationPage<LocationOption>>>
{
    public Task<Result<LocationPage<LocationOption>>> Handle(
        LocationOptionsQuery request,
        CancellationToken cancellationToken) =>
        service.OptionsAsync(
            request.Kind,
            request.GovernorateId,
            request.CityId,
            request.Language,
            request.Page,
            request.PageSize,
            cancellationToken);
}
