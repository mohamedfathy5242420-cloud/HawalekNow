using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetPublicBranch;

public sealed record GetPublicBranchQuery(Guid Id) : IRequest<Result<PublicBranchDto>>;
