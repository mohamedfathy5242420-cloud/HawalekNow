using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.GetProductTrash;

public sealed record GetProductTrashQuery(
    Guid ActorId,
    Guid StoreId,
    int Page = 1,
    int PageSize = 20)
    : IRequest<Result<CatalogPage<ProductTrashDto>>>;
