using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.UpdateBranch;

public sealed record UpdateBranchCommand(
    Guid ActorId,
    Guid StoreId,
    Guid Id,
    BranchUpdateWrite Value)
    : IRequest<Result<BranchDto>>;
