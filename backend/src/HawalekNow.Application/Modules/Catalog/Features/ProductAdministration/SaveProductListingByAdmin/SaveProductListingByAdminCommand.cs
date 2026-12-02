using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SaveProductListingByAdmin;

public sealed record SaveProductListingByAdminCommand(
    Guid ActorId,
    Guid Id,
    Guid BranchId,
    AdminProductListingWrite Value)
    : IRequest<Result<ProductDto>>;
