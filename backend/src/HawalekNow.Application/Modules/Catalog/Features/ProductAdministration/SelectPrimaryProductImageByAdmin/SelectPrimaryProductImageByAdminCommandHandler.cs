using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SelectPrimaryProductImageByAdmin;

public sealed class SelectPrimaryProductImageByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<SelectPrimaryProductImageByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        SelectPrimaryProductImageByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.SelectPrimaryImageAsync(
            request.ActorId,
            request.Id,
            request.ImageId,
            request.Value,
            cancellationToken);
}
