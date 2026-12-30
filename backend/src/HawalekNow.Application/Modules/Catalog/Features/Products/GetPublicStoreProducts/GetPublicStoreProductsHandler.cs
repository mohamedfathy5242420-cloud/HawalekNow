using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicStoreProducts;

public sealed class GetPublicStoreProductsHandler(IPublicProductDirectory directory)
    : IRequestHandler<GetPublicStoreProductsQuery, Result<CatalogPage<PublicStoreProductDto>>>
{
    public Task<Result<CatalogPage<PublicStoreProductDto>>> Handle(
        GetPublicStoreProductsQuery request,
        CancellationToken cancellationToken) =>
        directory.StoreAsync(request.StoreId, request.Page, request.PageSize, cancellationToken);
}
