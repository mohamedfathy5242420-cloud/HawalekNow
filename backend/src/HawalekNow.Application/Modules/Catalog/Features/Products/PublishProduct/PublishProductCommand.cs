using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.PublishProduct;

public sealed record PublishProductCommand(Guid ActorId, Guid Id, string RowVersion) : IRequest<Result<ProductDto>>;
