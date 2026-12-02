using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.UpdateProduct;

public sealed class UpdateProductHandler(IProductService service)
    : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken) =>
        service.UpdateAsync(
            request.ActorId,
            request.Id,
            request.Value,
            cancellationToken);
}
