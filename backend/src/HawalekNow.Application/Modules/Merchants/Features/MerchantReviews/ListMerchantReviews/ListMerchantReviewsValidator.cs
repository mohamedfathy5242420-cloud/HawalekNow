using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ListMerchantReviews;

public sealed class ListMerchantReviewsValidator : AbstractValidator<ListMerchantReviewsQuery>
{
    public ListMerchantReviewsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(
                value.Page,
                value.PageSize)
            && MerchantReviewInput.Status(value.Status));
    }
}
