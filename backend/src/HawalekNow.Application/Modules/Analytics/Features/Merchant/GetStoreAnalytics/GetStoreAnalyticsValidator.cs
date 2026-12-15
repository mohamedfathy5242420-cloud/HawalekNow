using FluentValidation;

namespace HawalekNow.Application.Modules.Analytics.Features.Merchant.GetStoreAnalytics;

public sealed class GetStoreAnalyticsValidator : AbstractValidator<GetStoreAnalyticsQuery>
{
    public GetStoreAnalyticsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
    }
}
