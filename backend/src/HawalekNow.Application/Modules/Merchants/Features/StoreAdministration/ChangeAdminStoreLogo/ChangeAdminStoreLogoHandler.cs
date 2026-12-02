using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ChangeAdminStoreLogo;

public sealed class ChangeAdminStoreLogoHandler(IStoreAdministration service)
    : IRequestHandler<ChangeAdminStoreLogoCommand, Result<StoreDto>>
{
    public Task<Result<StoreDto>> Handle(
        ChangeAdminStoreLogoCommand request,
        CancellationToken cancellationToken) =>
        service.ChangeLogoAsync(
            request.ActorId,
            request.Id,
            request.RowVersion,
            request.Content,
            request.Reason,
            cancellationToken);
}
