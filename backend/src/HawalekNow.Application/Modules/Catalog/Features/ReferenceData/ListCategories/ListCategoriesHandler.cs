using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.ListCategories;

public sealed class ListCategoriesHandler(ICatalogQueries service)
    : IRequestHandler<ListCategoriesQuery, Result<CatalogPage<CatalogOption>>>
{
    public Task<Result<CatalogPage<CatalogOption>>> Handle(
        ListCategoriesQuery request,
        CancellationToken cancellationToken) =>
        service.CategoriesAsync(
            request.ActivityId,
            request.ParentId,
            request.Language,
            request.Page,
            request.PageSize,
            cancellationToken);
}
