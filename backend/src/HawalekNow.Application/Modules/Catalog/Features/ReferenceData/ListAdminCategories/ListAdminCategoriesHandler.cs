using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.ListAdminCategories;

public sealed class ListAdminCategoriesHandler(ICatalogQueries service)
    : IRequestHandler<ListAdminCategoriesQuery, Result<CatalogPage<CategoryAdminDto>>>
{
    public Task<Result<CatalogPage<CategoryAdminDto>>> Handle(
        ListAdminCategoriesQuery request,
        CancellationToken cancellationToken) =>
        service.AdminCategoriesAsync(
            request.ActivityId,
            request.ParentId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
