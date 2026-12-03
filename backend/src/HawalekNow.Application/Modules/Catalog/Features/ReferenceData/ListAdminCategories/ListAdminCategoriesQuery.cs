using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.ListAdminCategories;

public sealed record ListAdminCategoriesQuery(
    Guid ActivityId,
    Guid? ParentId,
    int Page = 1,
    int PageSize = 30)
    : IRequest<Result<CatalogPage<CategoryAdminDto>>>;
