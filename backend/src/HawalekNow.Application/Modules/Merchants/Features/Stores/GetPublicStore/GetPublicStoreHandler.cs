using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetPublicStore;

public sealed class GetPublicStoreHandler(IStoreService service)
    : IRequestHandler<GetPublicStoreQuery, Result<PublicStoreDto>>
{
    public Task<Result<PublicStoreDto>> Handle(
        GetPublicStoreQuery request,
        CancellationToken cancellationToken) =>
        service.PublicAsync(
            request.Id,
            cancellationToken);
}
