using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.DeleteCategory;

public sealed class DeleteCategoryHandler(ICatalogAdministration service)
    : IRequestHandler<DeleteCategoryCommand, Result>
{
    public Task<Result> Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken) =>
        service.DeleteCategoryAsync(
            request.Id,
            request.RowVersion,
            cancellationToken);
}
