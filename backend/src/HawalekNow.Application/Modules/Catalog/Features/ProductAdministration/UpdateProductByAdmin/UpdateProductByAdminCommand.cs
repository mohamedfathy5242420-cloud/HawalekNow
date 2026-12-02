using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UpdateProductByAdmin;

public sealed record UpdateProductByAdminCommand(
    Guid ActorId,
    Guid Id,
    AdminProductUpdateWrite Value)
    : IRequest<Result<ProductDto>>;
