using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetPublicBranch;

public sealed class GetPublicBranchHandler(IBranchService service)
    : IRequestHandler<GetPublicBranchQuery, Result<PublicBranchDto>>
{
    public Task<Result<PublicBranchDto>> Handle(
        GetPublicBranchQuery request,
        CancellationToken cancellationToken) =>
        service.PublicAsync(
            request.Id,
            cancellationToken);
}
