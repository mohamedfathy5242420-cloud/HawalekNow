using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProduct;

public sealed record GetAdminProductQuery(Guid ActorId, Guid Id) : IRequest<Result<ProductDto>>;
