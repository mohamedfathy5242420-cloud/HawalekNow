using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetPublicBranches;

public sealed class GetPublicBranchesHandler(IBranchService service)
    : IRequestHandler<GetPublicBranchesQuery, Result<MerchantPage<PublicBranchDto>>>
{
    public Task<Result<MerchantPage<PublicBranchDto>>> Handle(
        GetPublicBranchesQuery request,
        CancellationToken cancellationToken) =>
        service.PublicListAsync(
            request.StoreId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
