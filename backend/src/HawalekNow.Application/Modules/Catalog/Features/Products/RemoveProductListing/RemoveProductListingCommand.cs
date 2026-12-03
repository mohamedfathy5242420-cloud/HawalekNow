using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.RemoveProductListing;

public sealed record RemoveProductListingCommand(
    Guid ActorId,
    Guid Id,
    Guid BranchId,
    ProductListingRemoveWrite Value)
    : IRequest<Result<ProductDto>>;
