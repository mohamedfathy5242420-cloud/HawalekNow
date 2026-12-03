using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetOwnBranches;

public sealed record GetOwnBranchesQuery(
    Guid ActorId,
    Guid StoreId,
    int Page = 1,
    int PageSize = 25)
    : IRequest<Result<MerchantPage<BranchDto>>>;
