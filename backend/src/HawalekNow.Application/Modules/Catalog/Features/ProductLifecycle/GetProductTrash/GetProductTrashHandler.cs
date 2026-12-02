using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.GetProductTrash;

public sealed class GetProductTrashHandler(IProductLifecycleService service)
    : IRequestHandler<GetProductTrashQuery, Result<CatalogPage<ProductTrashDto>>>
{
    public Task<Result<CatalogPage<ProductTrashDto>>> Handle(
        GetProductTrashQuery request,
        CancellationToken cancellationToken) =>
        service.TrashAsync(
            request.ActorId,
            request.StoreId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
