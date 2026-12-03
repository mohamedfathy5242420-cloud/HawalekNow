using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminStore;

public sealed record UpdateAdminStoreCommand(
    Guid ActorId,
    Guid Id,
    AdminStoreUpdateWrite Value)
    : IRequest<Result<StoreDto>>;
