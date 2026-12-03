using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.RemoveProductListingByAdmin;

public sealed class RemoveProductListingByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<RemoveProductListingByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        RemoveProductListingByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.RemoveListingAsync(
            request.ActorId,
            request.Id,
            request.BranchId,
            request.Value,
            cancellationToken);
}
