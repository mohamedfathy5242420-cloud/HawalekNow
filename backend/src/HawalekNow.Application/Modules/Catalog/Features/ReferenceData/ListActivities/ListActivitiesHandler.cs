using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.ListActivities;

public sealed class ListActivitiesHandler(ICatalogQueries service)
    : IRequestHandler<ListActivitiesQuery, Result<CatalogPage<CatalogOption>>>
{
    public Task<Result<CatalogPage<CatalogOption>>> Handle(
        ListActivitiesQuery request,
        CancellationToken cancellationToken) =>
        service.ActivitiesAsync(
            request.Language,
            request.Page,
            request.PageSize,
            cancellationToken);
}
