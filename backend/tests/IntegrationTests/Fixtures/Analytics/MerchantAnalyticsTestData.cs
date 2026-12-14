using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.Analytics;

public static class MerchantAnalyticsTestData
{
    public static async Task<Result<StoreAnalyticsDto>> StoreAsync(IdentityApiFactory factory, Guid actor, Guid store)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IMerchantAnalytics>().StoreAsync(actor, store, default);
    }

    public static async Task<Result<ProductAnalyticsPage>> ProductsAsync(IdentityApiFactory factory, Guid actor, Guid store, int page = 1, int size = 20)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IMerchantAnalytics>().ProductsAsync(actor, store, page, size, default);
    }

    public static async Task FavoriteAsync(IdentityApiFactory factory, Guid actor, Guid target, bool product, bool saved)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IFavoriteService>();
        Assert.True((product ? await service.SetProductAsync(actor, target, saved, default)
            : await service.SetStoreAsync(actor, target, saved, default)).IsSuccess);
    }
}
