using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminBranch;

public sealed class UpdateAdminBranchHandler(IStoreAdministration service)
    : IRequestHandler<UpdateAdminBranchCommand, Result<BranchDto>>
{
    public Task<Result<BranchDto>> Handle(
        UpdateAdminBranchCommand request,
        CancellationToken cancellationToken) =>
        service.UpdateBranchAsync(
            request.ActorId,
            request.StoreId,
            request.Id,
            request.Value,
            cancellationToken);
}
