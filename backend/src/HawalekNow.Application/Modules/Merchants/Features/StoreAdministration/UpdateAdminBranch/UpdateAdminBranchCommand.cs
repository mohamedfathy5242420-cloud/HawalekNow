using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminBranch;

public sealed record UpdateAdminBranchCommand(
    Guid ActorId,
    Guid StoreId,
    Guid Id,
    AdminBranchUpdateWrite Value)
    : IRequest<Result<BranchDto>>;
