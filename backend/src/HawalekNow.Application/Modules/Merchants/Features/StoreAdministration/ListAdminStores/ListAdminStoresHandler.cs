using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ListAdminStores;

public sealed class ListAdminStoresHandler(IStoreAdministration service)
    : IRequestHandler<ListAdminStoresQuery, Result<MerchantPage<AdminStoreDto>>>
{
    public Task<Result<MerchantPage<AdminStoreDto>>> Handle(
        ListAdminStoresQuery request,
        CancellationToken cancellationToken) =>
        service.ListAsync(
            request.ActorId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
