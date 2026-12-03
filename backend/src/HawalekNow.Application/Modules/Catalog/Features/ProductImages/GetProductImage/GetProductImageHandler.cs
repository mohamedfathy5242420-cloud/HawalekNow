using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.GetProductImage;

public sealed class GetProductImageHandler(IProductImageService service)
    : IRequestHandler<GetProductImageQuery, Result<byte[]>>
{
    public Task<Result<byte[]>> Handle(
        GetProductImageQuery request,
        CancellationToken cancellationToken) =>
        service.ReadAsync(
            request.ActorId,
            request.Id,
            request.ImageId,
            request.Variant,
            cancellationToken);
}
