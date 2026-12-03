using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProducts;

public sealed class GetOwnProductsHandler(IProductService service)
    : IRequestHandler<GetOwnProductsQuery, Result<CatalogPage<ProductListItemDto>>>
{
    public Task<Result<CatalogPage<ProductListItemDto>>> Handle(
        GetOwnProductsQuery request,
        CancellationToken cancellationToken) =>
        service.ListAsync(request.ActorId, request.StoreId, request.Page, request.PageSize, cancellationToken);
}
