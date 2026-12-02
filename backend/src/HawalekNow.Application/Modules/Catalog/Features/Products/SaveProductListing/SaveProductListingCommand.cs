using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.SaveProductListing;

public sealed record SaveProductListingCommand(
    Guid ActorId,
    Guid Id,
    Guid BranchId,
    ProductListingWrite Value)
    : IRequest<Result<ProductDto>>;
