using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchUnavailablePagingTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Setting_filters_before_pagination_and_changes_are_visible_in_new_scope_without_reindex()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchOrderingTestData.CreateAsync(database, factory);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var options = new SearchOptions("cotton", 0, 0, PageSize: 5, CategoryId: seed.Source.Category.Id);
        using var scope = factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ISearchService>();
        var settings = scope.ServiceProvider.GetRequiredService<ISearchSettingsService>();
        var initial = (await settings.GetAsync(admin.Id, default)).Value;
        Assert.True((await service.SearchAsync(options, default)).Value.HasMore);
        Assert.Equal(seed.ProductIds["C"], Assert.Single((await service.SearchAsync(options with { Page = 2 }, default)).Value.Items).ProductId);
        var hidden = await settings.UpdateAsync(admin.Id, new(false, initial.RowVersion, "hide unavailable"), default);
        Assert.True(hidden.IsSuccess);
        using (var fresh = factory.Services.CreateScope())
        {
            var search = fresh.ServiceProvider.GetRequiredService<ISearchService>();
            var page = (await search.SearchAsync(options, default)).Value;
            Assert.Equal(5, page.Items.Length);
            Assert.False(page.HasMore);
            Assert.Empty((await search.SearchAsync(options with { Page = 2 }, default)).Value.Items);
        }
        Assert.True((await settings.UpdateAsync(admin.Id, new(true, hidden.Value.RowVersion, "show unavailable"), default)).IsSuccess);
        Assert.True((await service.SearchAsync(options, default)).Value.HasMore);
    }
}
