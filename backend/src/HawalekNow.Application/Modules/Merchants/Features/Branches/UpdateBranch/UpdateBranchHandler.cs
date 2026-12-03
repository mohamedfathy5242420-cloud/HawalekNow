using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.UpdateBranch;

public sealed class UpdateBranchHandler(IBranchService service)
    : IRequestHandler<UpdateBranchCommand, Result<BranchDto>>
{
    public Task<Result<BranchDto>> Handle(
        UpdateBranchCommand request,
        CancellationToken cancellationToken) =>
        service.UpdateAsync(
            request.ActorId,
            request.StoreId,
            request.Id,
            request.Value,
            cancellationToken);
}
