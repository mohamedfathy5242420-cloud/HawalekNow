using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.AdminLocations;

public sealed class AdminLocationsHandler(ILocationQueries service)
    : IRequestHandler<AdminLocationsQuery, Result<LocationPage<LocationAdminDto>>>
{
    public Task<Result<LocationPage<LocationAdminDto>>> Handle(
        AdminLocationsQuery request,
        CancellationToken cancellationToken) =>
        service.AdminAsync(
            request.Kind,
            request.GovernorateId,
            request.CityId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
