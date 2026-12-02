using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStore;

public sealed record ReadAdminStoreQuery(Guid ActorId, Guid Id) : IRequest<Result<AdminStoreDto>>;
