using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchRefreshConcurrencyTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Parallel_discovery_and_projection_refresh_preserve_live_tabs_after_store_and_category_renames()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            var store = await context.Set<Store>().SingleAsync(value => value.Id == seed.Store.Id);
            context.Entry(store).Property(value => value.Name).CurrentValue = "Fresh Shop";
            (await context.Set<Category>().SingleAsync(value => value.Id == seed.Category.Id)).Rename("تصنيف جديد", "Fresh Category");
            await context.SaveChangesAsync();
        }
        async Task ReadAsync()
        {
            using var scope = factory.Services.CreateScope();
            var found = await scope.ServiceProvider.GetRequiredService<ISearchService>().DiscoverAsync(new(Latitude: 0, Longitude: 0), CancellationToken.None);
            Assert.True(found.IsSuccess);
            Assert.Equal(2, found.Value.Products!.Items.Length);
            Assert.Equal("Fresh Shop", Assert.Single(found.Value.Stores!.Items).Name);
            Assert.Equal("Fresh Category", Assert.Single(found.Value.Categories!.Items).NameEn);
        }
        async Task RefreshAsync()
        {
            using var scope = factory.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
        }
        await Task.WhenAll(ReadAsync(), RefreshAsync(), ReadAsync(), ReadAsync(), RefreshAsync(), ReadAsync(), ReadAsync());
    }
}
