using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ResubmitMerchant;

public sealed class ResubmitMerchantValidator : AbstractValidator<ResubmitMerchantCommand>
{
    public ResubmitMerchantValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.RowVersion).Must(MerchantReviewInput.Version);
    }
}
