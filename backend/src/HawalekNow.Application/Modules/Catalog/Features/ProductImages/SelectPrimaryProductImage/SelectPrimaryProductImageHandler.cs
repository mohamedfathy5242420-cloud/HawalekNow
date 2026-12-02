using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.SelectPrimaryProductImage;

public sealed class SelectPrimaryProductImageHandler(IProductImageService service)
    : IRequestHandler<SelectPrimaryProductImageCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        SelectPrimaryProductImageCommand request,
        CancellationToken cancellationToken) =>
        service.SelectPrimaryAsync(
            request.ActorId,
            request.Id,
            request.ImageId,
            request.RowVersion,
            cancellationToken);
}
