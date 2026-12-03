using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.RemoveProductListingByAdmin;

public sealed record RemoveProductListingByAdminCommand(
    Guid ActorId,
    Guid Id,
    Guid BranchId,
    AdminProductListingRemoveWrite Value)
    : IRequest<Result<ProductDto>>;
