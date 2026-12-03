using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProduct;

public sealed class GetAdminProductQueryHandler(IProductAdministration service)
    : IRequestHandler<GetAdminProductQuery, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        GetAdminProductQuery request,
        CancellationToken cancellationToken) =>
        service.ReadAsync(
            request.ActorId,
            request.Id,
            cancellationToken);
}
