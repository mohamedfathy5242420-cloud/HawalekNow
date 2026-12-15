using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.IntegrationTests.Fixtures.FoundationAnalyticsPorts;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public static class FoundationAnalyticsPorts
{
    public static IServiceCollection AddFoundationAnalyticsPorts(this IServiceCollection services) => services
        .AddScoped<IAnalyticsCapture, UnusedAnalytics>()
        .AddScoped<IMerchantAnalytics, UnusedAnalytics>();
}
