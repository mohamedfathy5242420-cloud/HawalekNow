using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.DeleteActivity;

public sealed class DeleteActivityHandler(ICatalogAdministration service)
    : IRequestHandler<DeleteActivityCommand, Result>
{
    public Task<Result> Handle(
        DeleteActivityCommand request,
        CancellationToken cancellationToken) =>
        service.DeleteActivityAsync(
            request.Id,
            request.RowVersion,
            cancellationToken);
}
