using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStoreLogo;

public sealed class ReadAdminStoreLogoHandler(IStoreAdministration service)
    : IRequestHandler<ReadAdminStoreLogoQuery, Result<byte[]>>
{
    public Task<Result<byte[]>> Handle(
        ReadAdminStoreLogoQuery request,
        CancellationToken cancellationToken) =>
        service.ReadLogoAsync(
            request.ActorId,
            request.Id,
            cancellationToken);
}
