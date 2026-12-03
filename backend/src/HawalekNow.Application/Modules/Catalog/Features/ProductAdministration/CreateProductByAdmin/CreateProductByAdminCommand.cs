using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.CreateProductByAdmin;

public sealed record CreateProductByAdminCommand(
    Guid ActorId,
    Guid StoreId,
    AdminProductCreateWrite Value)
    : IRequest<Result<ProductDto>>;
