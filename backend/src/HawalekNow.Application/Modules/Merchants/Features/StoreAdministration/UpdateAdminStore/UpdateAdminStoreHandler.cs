using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminStore;

public sealed class UpdateAdminStoreHandler(IStoreAdministration service)
    : IRequestHandler<UpdateAdminStoreCommand, Result<StoreDto>>
{
    public Task<Result<StoreDto>> Handle(
        UpdateAdminStoreCommand request,
        CancellationToken cancellationToken) =>
        service.UpdateAsync(
            request.ActorId,
            request.Id,
            request.Value,
            cancellationToken);
}
