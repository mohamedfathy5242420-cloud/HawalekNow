using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.GetOwnMerchantReview;

public sealed class GetOwnMerchantReviewValidator : AbstractValidator<GetOwnMerchantReviewQuery>
{
    public GetOwnMerchantReviewValidator() => RuleFor(value => value.ActorId).NotEmpty();
}
