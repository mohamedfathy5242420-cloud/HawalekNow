using FluentValidation;

namespace HawalekNow.Application.Modules.Analytics.Features.Merchant.GetProductAnalytics;

public sealed class GetProductAnalyticsValidator : AbstractValidator<GetProductAnalyticsQuery>
{
    public GetProductAnalyticsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
