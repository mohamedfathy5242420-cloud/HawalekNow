using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.AdminActivityChanges;

public sealed class AdminActivityChangesHandler(IActivityChangeService service)
    : IRequestHandler<AdminActivityChangesQuery, Result<MerchantPage<ActivityChangeDto>>>
{
    public Task<Result<MerchantPage<ActivityChangeDto>>> Handle(
        AdminActivityChangesQuery request,
        CancellationToken cancellationToken) =>
        service.AdminListAsync(
            request.ActorId,
            request.Status,
            request.Page,
            request.PageSize,
            cancellationToken);
}
