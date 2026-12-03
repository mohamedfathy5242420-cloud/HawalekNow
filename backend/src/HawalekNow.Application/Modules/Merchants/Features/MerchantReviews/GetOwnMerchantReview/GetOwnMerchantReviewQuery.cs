using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.GetOwnMerchantReview;

public sealed record GetOwnMerchantReviewQuery(Guid ActorId) : IRequest<Result<MerchantReviewDto>>;
