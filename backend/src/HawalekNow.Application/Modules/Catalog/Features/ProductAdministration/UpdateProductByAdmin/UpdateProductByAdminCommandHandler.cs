using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UpdateProductByAdmin;

public sealed class UpdateProductByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<UpdateProductByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        UpdateProductByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.UpdateAsync(
            request.ActorId,
            request.Id,
            request.Value,
            cancellationToken);
}
