using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.Analytics;

public static class AnalyticsTestData
{
    public static async Task<ProductPublicationSetup> ReadyAsync(SqlDatabase database, IdentityApiFactory factory)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using var context = database.CreateContext();
        Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
            ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        return setup;
    }

    public static async Task<Result> CaptureAsync(IdentityApiFactory factory, AnalyticsActor actor, AnalyticsWrite value)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IAnalyticsCapture>().CaptureAsync(actor, value, default);
    }
}
