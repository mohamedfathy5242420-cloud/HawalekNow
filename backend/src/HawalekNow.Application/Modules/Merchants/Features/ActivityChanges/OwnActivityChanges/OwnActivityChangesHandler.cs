using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.OwnActivityChanges;

public sealed class OwnActivityChangesHandler(IActivityChangeService service)
    : IRequestHandler<OwnActivityChangesQuery, Result<MerchantPage<ActivityChangeDto>>>
{
    public Task<Result<MerchantPage<ActivityChangeDto>>> Handle(
        OwnActivityChangesQuery request,
        CancellationToken cancellationToken) =>
        service.OwnListAsync(
            request.ActorId,
            request.StoreId,
            request.Page,
            request.PageSize,
            cancellationToken);
}
