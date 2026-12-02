using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.PublishProduct;

public sealed class PublishProductHandler(IProductService service)
    : IRequestHandler<PublishProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        PublishProductCommand request,
        CancellationToken cancellationToken) =>
        service.PublishAsync(
            request.ActorId,
            request.Id,
            request.RowVersion,
            cancellationToken);
}
