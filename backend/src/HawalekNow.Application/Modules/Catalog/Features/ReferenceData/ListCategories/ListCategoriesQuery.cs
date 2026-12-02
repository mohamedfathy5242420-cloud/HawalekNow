using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.ListCategories;

public sealed record ListCategoriesQuery(
    Guid ActivityId,
    Guid? ParentId,
    string Language = "ar",
    int Page = 1,
    int PageSize = 30)
    : IRequest<Result<CatalogPage<CatalogOption>>>;
