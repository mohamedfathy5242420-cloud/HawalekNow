using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.CreateProduct;

public sealed record CreateProductCommand(
    Guid ActorId,
    Guid StoreId,
    ProductCreateWrite Value)
    : IRequest<Result<ProductDto>>;
