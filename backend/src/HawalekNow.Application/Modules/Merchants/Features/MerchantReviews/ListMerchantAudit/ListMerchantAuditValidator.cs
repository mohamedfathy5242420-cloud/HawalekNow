using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ListMerchantAudit;

public sealed class ListMerchantAuditValidator : AbstractValidator<ListMerchantAuditQuery>
{
    public ListMerchantAuditValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(value.Page, value.PageSize));
    }
}
