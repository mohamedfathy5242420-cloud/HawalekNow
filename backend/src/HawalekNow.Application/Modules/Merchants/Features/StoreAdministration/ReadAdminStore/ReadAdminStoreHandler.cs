using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStore;

public sealed class ReadAdminStoreHandler(IStoreAdministration service)
    : IRequestHandler<ReadAdminStoreQuery, Result<AdminStoreDto>>
{
    public Task<Result<AdminStoreDto>> Handle(
        ReadAdminStoreQuery request,
        CancellationToken cancellationToken) =>
        service.ReadAsync(
            request.ActorId,
            request.Id,
            cancellationToken);
}
