using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ListMerchantAudit;

public sealed class ListMerchantAuditHandler(IMerchantReviewService service)
    : IRequestHandler<ListMerchantAuditQuery, Result<MerchantPage<MerchantAuditDto>>>
{
    public Task<Result<MerchantPage<MerchantAuditDto>>> Handle(
        ListMerchantAuditQuery request,
        CancellationToken cancellationToken) =>
        service.AuditAsync(
            request.ActorId,
            request.Id,
            request.Page,
            request.PageSize,
            cancellationToken);
}
