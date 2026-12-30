using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProductPages;

public sealed record GetPublicProductPagesQuery(int Page = 1, int PageSize = 1000)
    : IRequest<Result<CatalogPage<PublicProductPageDto>>>;
