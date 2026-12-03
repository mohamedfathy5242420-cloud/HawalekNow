using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.DeleteProduct;

public sealed record DeleteProductCommand(Guid ActorId, Guid Id, string RowVersion) : IRequest<Result<ProductDto>>;
