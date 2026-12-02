using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProduct;

public sealed class GetPublicProductHandler(IProductService service)
    : IRequestHandler<GetPublicProductQuery, Result<PublicProductDto>>
{
    public Task<Result<PublicProductDto>> Handle(
        GetPublicProductQuery request,
        CancellationToken cancellationToken) =>
        service.PublicAsync(
            request.Id,
            cancellationToken);
}
