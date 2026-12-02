using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ReviewMerchant;

public sealed record ReviewMerchantCommand(
    Guid ActorId,
    Guid Id,
    MerchantReviewAction Action,
    MerchantReviewWrite Value)
    : IRequest<Result<MerchantReviewDto>>;
