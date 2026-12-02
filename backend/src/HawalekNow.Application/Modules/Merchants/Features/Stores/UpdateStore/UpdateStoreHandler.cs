using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.UpdateStore;

public sealed class UpdateStoreHandler(IStoreService service) : IRequestHandler<UpdateStoreCommand, Result<StoreDto>>
{
    public Task<Result<StoreDto>> Handle(
        UpdateStoreCommand request,
        CancellationToken cancellationToken) =>
        service.UpdateAsync(
            request.ActorId,
            request.Id,
            request.Value,
            cancellationToken);
}
