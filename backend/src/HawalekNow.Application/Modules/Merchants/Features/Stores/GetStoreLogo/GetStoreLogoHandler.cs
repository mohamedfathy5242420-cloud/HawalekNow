using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetStoreLogo;

public sealed class GetStoreLogoHandler(IStoreService service) : IRequestHandler<GetStoreLogoQuery, Result<byte[]>>
{
    public Task<Result<byte[]>> Handle(
        GetStoreLogoQuery request,
        CancellationToken cancellationToken) =>
        service.ReadLogoAsync(
            request.ActorId,
            request.Id,
            cancellationToken);
}
