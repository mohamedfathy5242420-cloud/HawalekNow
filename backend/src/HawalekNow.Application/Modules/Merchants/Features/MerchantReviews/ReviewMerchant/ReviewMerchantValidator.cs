using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ReviewMerchant;

public sealed class ReviewMerchantValidator : AbstractValidator<ReviewMerchantCommand>
{
    public ReviewMerchantValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Write(value.Value, value.Action));
    }
}
