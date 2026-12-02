using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SelectPrimaryProductImageByAdmin;

public sealed record SelectPrimaryProductImageByAdminCommand(
    Guid ActorId,
    Guid Id,
    Guid ImageId,
    AdminProductVersionWrite Value)
    : IRequest<Result<ProductDto>>;
