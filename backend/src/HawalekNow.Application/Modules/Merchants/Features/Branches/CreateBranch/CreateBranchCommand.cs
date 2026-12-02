using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.CreateBranch;

public sealed record CreateBranchCommand(Guid ActorId, Guid StoreId, BranchWrite Value) : IRequest<Result<BranchDto>>;
