using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.UploadProductImage;

public sealed class UploadProductImageHandler(IProductImageService service)
    : IRequestHandler<UploadProductImageCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        UploadProductImageCommand request,
        CancellationToken cancellationToken) =>
        service.UploadAsync(
            request.ActorId,
            request.Id,
            request.RowVersion,
            request.Input,
            cancellationToken);
}
