using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProducts;

public sealed class GetAdminProductsQueryHandler(IProductAdministration service)
    : IRequestHandler<GetAdminProductsQuery, Result<CatalogPage<ProductDto>>>
{
    public Task<Result<CatalogPage<ProductDto>>> Handle(
        GetAdminProductsQuery request,
        CancellationToken cancellationToken) =>
        service.ListAsync(
            request.ActorId,
            request.StoreId,
            request.Trash,
            request.Page,
            request.PageSize,
            cancellationToken);
}
