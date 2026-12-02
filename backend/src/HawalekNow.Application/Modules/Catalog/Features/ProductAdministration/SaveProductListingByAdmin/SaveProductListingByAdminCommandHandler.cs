using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SaveProductListingByAdmin;

public sealed class SaveProductListingByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<SaveProductListingByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        SaveProductListingByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.SaveListingAsync(
            request.ActorId,
            request.Id,
            request.BranchId,
            request.Value,
            cancellationToken);
}
