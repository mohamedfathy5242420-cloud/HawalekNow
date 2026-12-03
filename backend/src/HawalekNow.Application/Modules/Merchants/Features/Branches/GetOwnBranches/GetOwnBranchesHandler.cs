using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetOwnBranches;

public sealed class GetOwnBranchesHandler(IBranchService service)
    : IRequestHandler<GetOwnBranchesQuery, Result<MerchantPage<BranchDto>>>
{
    public Task<Result<MerchantPage<BranchDto>>> Handle(
        GetOwnBranchesQuery request,
        CancellationToken cancellationToken) =>
        service.OwnListAsync(
            request.ActorId,
            request.StoreId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
