using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Analytics;

public static class AnalyticsRegistration
{
    public static IServiceCollection AddAnalytics(this IServiceCollection services) => services
        .AddScoped<AnalyticsCapture>()
        .AddScoped<IMerchantAnalytics, MerchantAnalytics>()
        .AddScoped<IAnalyticsCapture>(provider => provider.GetRequiredService<AnalyticsCapture>())
        .AddScoped<IAnalyticsFavoriteCapture>(provider => provider.GetRequiredService<AnalyticsCapture>());
}
