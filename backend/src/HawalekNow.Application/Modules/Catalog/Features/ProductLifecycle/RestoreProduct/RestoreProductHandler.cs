using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.RestoreProduct;

public sealed class RestoreProductHandler(IProductLifecycleService service)
    : IRequestHandler<RestoreProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        RestoreProductCommand request,
        CancellationToken cancellationToken) =>
        service.RestoreAsync(
            request.ActorId,
            request.Id,
            request.RowVersion,
            cancellationToken);
}
