using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.ListAdminActivities;

public sealed class ListAdminActivitiesHandler(ICatalogQueries service)
    : IRequestHandler<ListAdminActivitiesQuery, Result<CatalogPage<ActivityAdminDto>>>
{
    public Task<Result<CatalogPage<ActivityAdminDto>>> Handle(
        ListAdminActivitiesQuery request,
        CancellationToken cancellationToken) =>
        service.AdminActivitiesAsync(
            request.Page,
            request.PageSize,
            cancellationToken);
}
