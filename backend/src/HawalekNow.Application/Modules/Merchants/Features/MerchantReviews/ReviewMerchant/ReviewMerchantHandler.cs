using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ReviewMerchant;

public sealed class ReviewMerchantHandler(IMerchantReviewService service)
    : IRequestHandler<ReviewMerchantCommand, Result<MerchantReviewDto>>
{
    public Task<Result<MerchantReviewDto>> Handle(
        ReviewMerchantCommand request,
        CancellationToken cancellationToken) =>
        service.ReviewAsync(
            request.ActorId,
            request.Id,
            request.Action,
            request.Value,
            cancellationToken);
}
