using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Infrastructure.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchPaginationTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task All_tabs_have_stable_distinct_pages_and_validate_default_and_maximum_sizes()
    {
        await using var factory = new IdentityApiFactory(database);
        var first = await SearchTestData.PreciseAsync(database, factory);
        var second = await SearchTestData.PreciseAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            await context.Database.ExecuteSqlInterpolatedAsync($"UPDATE merchants.Branches SET AreaId={first.Branches[0].AreaId},CityId={first.Branches[0].CityId},GovernorateId={first.Branches[0].GovernorateId} WHERE StoreId={second.Store.Id}");
        }
        using (var refresh = factory.Services.CreateScope())
            await refresh.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
        SearchResponse? prior = null;
        SearchResponse? firstPage = null;
        foreach (var page in new[] { 1, 2, 1 })
        {
            using var scope = factory.Services.CreateScope();
            var result = await scope.ServiceProvider.GetRequiredService<ISearchService>().DiscoverAsync(new(AreaId: first.Branches[0].AreaId, Page: page, PageSize: 1), CancellationToken.None);
            Assert.True(result.IsSuccess);
            var current = result.Value;
            Assert.Single(current.Products!.Items);
            Assert.Single(current.Stores!.Items);
            Assert.Single(current.Categories!.Items);
            if (page == 1 && firstPage is null)
            {
                firstPage = current;
                Assert.True(current.Products.HasMore);
                Assert.True(current.Stores.HasMore);
                Assert.True(current.Categories.HasMore);
            }
            else if (page == 2)
            {
                Assert.NotEqual(prior!.Products!.Items[0].ListingId, current.Products.Items[0].ListingId);
                Assert.NotEqual(prior.Stores!.Items[0].StoreId, current.Stores.Items[0].StoreId);
                Assert.NotEqual(prior.Categories!.Items[0].CategoryId, current.Categories.Items[0].CategoryId);
                Assert.False(current.Stores.HasMore);
                Assert.False(current.Categories.HasMore);
            }
            else
            {
                Assert.Equal(firstPage!.Products!.Items[0].ListingId, current.Products.Items[0].ListingId);
                Assert.Equal(firstPage.Stores!.Items[0].StoreId, current.Stores.Items[0].StoreId);
                Assert.Equal(firstPage.Categories!.Items[0].CategoryId, current.Categories.Items[0].CategoryId);
            }
            prior = current;
        }
        using var validation = factory.Services.CreateScope();
        var service = validation.ServiceProvider.GetRequiredService<ISearchService>();
        var defaultPage = await service.SearchAsync(new(AreaId: first.Branches[0].AreaId), CancellationToken.None);
        Assert.Equal(20, defaultPage.Value.PageSize);
        Assert.True((await service.SearchAsync(new(AreaId: first.Branches[0].AreaId, PageSize: 50), CancellationToken.None)).IsSuccess);
        Assert.False((await service.SearchAsync(new(AreaId: first.Branches[0].AreaId, PageSize: 51), CancellationToken.None)).IsSuccess);
        Assert.False((await service.SearchAsync(new(AreaId: first.Branches[0].AreaId, Page: 0), CancellationToken.None)).IsSuccess);
        Assert.False((await service.SearchAsync(new(AreaId: first.Branches[0].AreaId, Page: 100001), CancellationToken.None)).IsSuccess);
    }
}
