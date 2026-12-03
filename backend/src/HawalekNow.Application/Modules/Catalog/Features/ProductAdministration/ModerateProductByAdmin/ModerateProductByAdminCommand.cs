using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.ModerateProductByAdmin;

public sealed record ModerateProductByAdminCommand(
    Guid ActorId,
    Guid Id,
    ProductAdminAction Action,
    AdminProductVersionWrite Value)
    : IRequest<Result<ProductDto>>;
