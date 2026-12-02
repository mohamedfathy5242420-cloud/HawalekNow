using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.AdminActivityChanges;

public sealed record AdminActivityChangesQuery(
    Guid ActorId,
    string? Status = null,
    int Page = 1,
    int PageSize = 25)
    : IRequest<Result<MerchantPage<ActivityChangeDto>>>;
