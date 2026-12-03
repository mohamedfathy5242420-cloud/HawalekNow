using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.ChangeStoreLogo;

public sealed class ChangeStoreLogoHandler(IStoreService service)
    : IRequestHandler<ChangeStoreLogoCommand, Result<StoreDto>>
{
    public Task<Result<StoreDto>> Handle(
        ChangeStoreLogoCommand request,
        CancellationToken cancellationToken) =>
        service.ChangeLogoAsync(
            request.ActorId,
            request.Id,
            request.RowVersion,
            request.Content,
            cancellationToken);
}
