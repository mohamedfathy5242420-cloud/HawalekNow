using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.RemoveProductImageByAdmin;

public sealed class RemoveProductImageByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<RemoveProductImageByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        RemoveProductImageByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.RemoveImageAsync(
            request.ActorId,
            request.Id,
            request.ImageId,
            request.Value,
            cancellationToken);
}
