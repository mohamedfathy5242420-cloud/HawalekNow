using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.SaveLocation;

public sealed class SaveLocationHandler(ILocationAdministration service)
    : IRequestHandler<SaveLocationCommand, Result<LocationAdminDto>>
{
    public Task<Result<LocationAdminDto>> Handle(
        SaveLocationCommand request,
        CancellationToken cancellationToken) =>
        service.SaveAsync(
            request.Kind,
            request.Id,
            request.Value,
            cancellationToken);
}
