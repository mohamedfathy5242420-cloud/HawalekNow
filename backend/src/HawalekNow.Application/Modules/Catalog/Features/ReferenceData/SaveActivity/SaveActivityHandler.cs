using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.SaveActivity;

public sealed class SaveActivityHandler(ICatalogAdministration service)
    : IRequestHandler<SaveActivityCommand, Result<ActivityAdminDto>>
{
    public Task<Result<ActivityAdminDto>> Handle(
        SaveActivityCommand request,
        CancellationToken cancellationToken) =>
        service.SaveActivityAsync(
            request.Id,
            request.Value,
            cancellationToken);
}
