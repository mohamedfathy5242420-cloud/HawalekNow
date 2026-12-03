using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.GetOwnMerchantReview;

public sealed class GetOwnMerchantReviewHandler(IMerchantReviewService service)
    : IRequestHandler<GetOwnMerchantReviewQuery, Result<MerchantReviewDto>>
{
    public Task<Result<MerchantReviewDto>> Handle(
        GetOwnMerchantReviewQuery request,
        CancellationToken cancellationToken) =>
        service.OwnAsync(
            request.ActorId,
            cancellationToken);
}
