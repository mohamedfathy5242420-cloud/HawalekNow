using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetOwnStore;

public sealed record GetOwnStoreQuery(Guid ActorId) : IRequest<Result<StoreDto>>;
