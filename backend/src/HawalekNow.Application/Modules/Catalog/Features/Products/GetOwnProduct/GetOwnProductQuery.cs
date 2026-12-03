using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProduct;

public sealed record GetOwnProductQuery(Guid ActorId, Guid Id) : IRequest<Result<ProductDto>>;
