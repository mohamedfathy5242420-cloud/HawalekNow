using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.RemoveProductImage;

public sealed class RemoveProductImageHandler(IProductImageService service)
    : IRequestHandler<RemoveProductImageCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        RemoveProductImageCommand request,
        CancellationToken cancellationToken) =>
        service.RemoveAsync(
            request.ActorId,
            request.Id,
            request.ImageId,
            request.RowVersion,
            cancellationToken);
}
