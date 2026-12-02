using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.CreateProduct;

public sealed class CreateProductHandler(IProductService service)
    : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken) =>
        service.CreateAsync(
            request.ActorId,
            request.StoreId,
            request.Value,
            cancellationToken);
}
