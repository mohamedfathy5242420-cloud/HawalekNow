using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetOwnStore;

public sealed class GetOwnStoreHandler(IStoreService service) : IRequestHandler<GetOwnStoreQuery, Result<StoreDto>>
{
    public Task<Result<StoreDto>> Handle(
        GetOwnStoreQuery request,
        CancellationToken cancellationToken) =>
        service.OwnAsync(
            request.ActorId,
            cancellationToken);
}
