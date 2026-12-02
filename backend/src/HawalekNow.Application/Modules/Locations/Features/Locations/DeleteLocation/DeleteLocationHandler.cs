using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.DeleteLocation;

public sealed class DeleteLocationHandler(ILocationAdministration service)
    : IRequestHandler<DeleteLocationCommand, Result>
{
    public Task<Result> Handle(
        DeleteLocationCommand request,
        CancellationToken cancellationToken) =>
        service.DeleteAsync(
            request.Kind,
            request.Id,
            request.RowVersion,
            cancellationToken);
}
