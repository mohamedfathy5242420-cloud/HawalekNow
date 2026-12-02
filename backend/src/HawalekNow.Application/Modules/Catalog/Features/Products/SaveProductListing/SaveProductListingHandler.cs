using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.SaveProductListing;

public sealed class SaveProductListingHandler(IProductService service)
    : IRequestHandler<SaveProductListingCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        SaveProductListingCommand request,
        CancellationToken cancellationToken) =>
        service.SaveListingAsync(
            request.ActorId,
            request.Id,
            request.BranchId,
            request.Value,
            cancellationToken);
}
