using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.CreateStore;

public sealed record CreateStoreCommand(Guid ActorId, StoreCreateWrite Value) : IRequest<Result<StoreDto>>;
