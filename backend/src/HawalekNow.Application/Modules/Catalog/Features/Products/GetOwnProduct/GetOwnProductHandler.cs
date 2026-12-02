using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProduct;

public sealed class GetOwnProductHandler(IProductService service)
    : IRequestHandler<GetOwnProductQuery, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        GetOwnProductQuery request,
        CancellationToken cancellationToken) =>
        service.OwnAsync(
            request.ActorId,
            request.Id,
            cancellationToken);
}
