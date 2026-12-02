using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ResubmitMerchant;

public sealed class ResubmitMerchantHandler(IMerchantReviewService service)
    : IRequestHandler<ResubmitMerchantCommand, Result<MerchantReviewDto>>
{
    public Task<Result<MerchantReviewDto>> Handle(
        ResubmitMerchantCommand request,
        CancellationToken cancellationToken) =>
        service.ResubmitAsync(
            request.ActorId,
            request.RowVersion,
            cancellationToken);
}
