using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.RemoveProductListing;

public sealed class RemoveProductListingHandler(IProductService service)
    : IRequestHandler<RemoveProductListingCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        RemoveProductListingCommand request,
        CancellationToken cancellationToken) =>
        service.RemoveListingAsync(
            request.ActorId,
            request.Id,
            request.BranchId,
            request.Value,
            cancellationToken);
}
