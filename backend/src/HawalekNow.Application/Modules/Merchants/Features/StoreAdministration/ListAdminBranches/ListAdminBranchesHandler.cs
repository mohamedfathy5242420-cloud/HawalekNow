using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ListAdminBranches;

public sealed class ListAdminBranchesHandler(IStoreAdministration service)
    : IRequestHandler<ListAdminBranchesQuery, Result<MerchantPage<BranchDto>>>
{
    public Task<Result<MerchantPage<BranchDto>>> Handle(
        ListAdminBranchesQuery request,
        CancellationToken cancellationToken) =>
        service.BranchesAsync(
            request.ActorId,
            request.StoreId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
