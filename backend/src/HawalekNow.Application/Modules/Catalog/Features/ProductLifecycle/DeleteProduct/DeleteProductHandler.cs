using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.DeleteProduct;

public sealed class DeleteProductHandler(IProductLifecycleService service)
    : IRequestHandler<DeleteProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken) =>
        service.DeleteAsync(
            request.ActorId,
            request.Id,
            request.RowVersion,
            cancellationToken);
}
