using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProducts;

public sealed record GetOwnProductsQuery(Guid ActorId, Guid StoreId, int Page = 1, int PageSize = 20)
    : IRequest<Result<CatalogPage<ProductListItemDto>>>;
