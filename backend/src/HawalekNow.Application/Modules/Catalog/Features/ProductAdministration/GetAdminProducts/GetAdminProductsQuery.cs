using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProducts;

public sealed record GetAdminProductsQuery(
    Guid ActorId,
    Guid StoreId,
    bool? Trash,
    int Page,
    int PageSize)
    : IRequest<Result<CatalogPage<ProductDto>>>;
