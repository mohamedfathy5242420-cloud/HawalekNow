using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationAnalyticsPorts;

internal sealed class UnusedAnalytics : IAnalyticsCapture, IMerchantAnalytics
{
    public Task<Result> CaptureAsync(AnalyticsActor actor, AnalyticsWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<StoreAnalyticsDto>> StoreAsync(Guid actorId, Guid storeId, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductAnalyticsPage>> ProductsAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    private static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
