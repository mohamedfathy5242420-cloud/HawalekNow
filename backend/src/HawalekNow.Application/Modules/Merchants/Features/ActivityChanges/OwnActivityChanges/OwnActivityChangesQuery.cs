using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.OwnActivityChanges;

public sealed record OwnActivityChangesQuery(
    Guid ActorId,
    Guid StoreId,
    int Page = 1,
    int PageSize = 25)
    : IRequest<Result<MerchantPage<ActivityChangeDto>>>;
