using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.UpdateStore;

public sealed record UpdateStoreCommand(Guid ActorId, Guid Id, StoreUpdateWrite Value) : IRequest<Result<StoreDto>>;
