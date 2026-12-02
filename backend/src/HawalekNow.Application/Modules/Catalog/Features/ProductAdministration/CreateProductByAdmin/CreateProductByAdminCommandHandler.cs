using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.CreateProductByAdmin;

public sealed class CreateProductByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<CreateProductByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        CreateProductByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.CreateAsync(
            request.ActorId,
            request.StoreId,
            request.Value,
            cancellationToken);
}
