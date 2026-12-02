using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.CreateBranch;

public sealed class CreateBranchHandler(IBranchService service)
    : IRequestHandler<CreateBranchCommand, Result<BranchDto>>
{
    public Task<Result<BranchDto>> Handle(
        CreateBranchCommand request,
        CancellationToken cancellationToken) =>
        service.CreateAsync(
            request.ActorId,
            request.StoreId,
            request.Value,
            cancellationToken);
}
