using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ModerateStore;

public sealed class ModerateStoreHandler(IStoreAdministration service)
    : IRequestHandler<ModerateStoreCommand, Result<StoreDto>>
{
    public Task<Result<StoreDto>> Handle(
        ModerateStoreCommand request,
        CancellationToken cancellationToken) =>
        service.ModerateAsync(
            request.ActorId,
            request.Id,
            request.Action,
            request.Value,
            cancellationToken);
}
