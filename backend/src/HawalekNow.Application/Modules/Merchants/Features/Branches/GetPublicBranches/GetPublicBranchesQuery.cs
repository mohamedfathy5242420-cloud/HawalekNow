using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetPublicBranches;

public sealed record GetPublicBranchesQuery(
    Guid StoreId,
    int Page = 1,
    int PageSize = 25)
    : IRequest<Result<MerchantPage<PublicBranchDto>>>;
