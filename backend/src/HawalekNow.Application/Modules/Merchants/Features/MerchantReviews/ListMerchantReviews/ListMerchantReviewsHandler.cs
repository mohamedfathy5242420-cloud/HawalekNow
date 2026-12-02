using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ListMerchantReviews;

public sealed class ListMerchantReviewsHandler(IMerchantReviewService service)
    : IRequestHandler<ListMerchantReviewsQuery, Result<MerchantPage<MerchantReviewDto>>>
{
    public Task<Result<MerchantPage<MerchantReviewDto>>> Handle(
        ListMerchantReviewsQuery request,
        CancellationToken cancellationToken) =>
        service.ListAsync(
            request.ActorId,
            request.Status,
            request.Page,
            request.PageSize,
            cancellationToken);
}
