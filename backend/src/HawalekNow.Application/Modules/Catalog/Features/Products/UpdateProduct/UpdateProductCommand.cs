using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid ActorId,
    Guid Id,
    ProductUpdateWrite Value)
    : IRequest<Result<ProductDto>>;
