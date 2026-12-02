using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProductImage;

public sealed class GetAdminProductImageQueryHandler(IProductAdministration service)
    : IRequestHandler<GetAdminProductImageQuery, Result<byte[]>>
{
    public Task<Result<byte[]>> Handle(
        GetAdminProductImageQuery request,
        CancellationToken cancellationToken) =>
        service.ReadImageAsync(
            request.ActorId,
            request.Id,
            request.ImageId,
            request.Variant,
            cancellationToken);
}
