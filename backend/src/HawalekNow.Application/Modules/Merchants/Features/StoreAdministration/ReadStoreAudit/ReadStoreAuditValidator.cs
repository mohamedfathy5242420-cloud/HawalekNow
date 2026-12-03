using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadStoreAudit;

public sealed class ReadStoreAuditValidator : AbstractValidator<ReadStoreAuditQuery>
{
    public ReadStoreAuditValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(value.Page, value.PageSize));
    }
}
