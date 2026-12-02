using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ModerateStore;

public sealed record ModerateStoreCommand(
    Guid ActorId,
    Guid Id,
    StoreAdministrationAction Action,
    StoreModerationWrite Value)
    : IRequest<Result<StoreDto>>;
