using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchUnavailableDiscoveryTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Hiding_only_unavailable_inventory_removes_local_category_but_preserves_eligible_store()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            var listings = await context.Set<ProductListing>().Where(value => value.ProductId == seed.Product.Id).ToArrayAsync();
            foreach (var listing in listings)
                listing.Update(listing.Price, ProductAvailability.Unavailable, DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        using var scope = factory.Services.CreateScope();
        var search = scope.ServiceProvider.GetRequiredService<ISearchService>();
        var settings = scope.ServiceProvider.GetRequiredService<ISearchSettingsService>();
        var options = new SearchOptions(Latitude: 0, Longitude: 0);
        var before = (await search.DiscoverAsync(options, default)).Value;
        Assert.Equal(2, before.Products!.Items.Length);
        Assert.Single(before.Categories!.Items);
        var version = (await settings.GetAsync(admin.Id, default)).Value.RowVersion;
        Assert.True((await settings.UpdateAsync(admin.Id, new(false, version, "inventory visibility test"), default)).IsSuccess);
        var after = (await search.DiscoverAsync(options, default)).Value;
        Assert.Empty(after.Products!.Items);
        Assert.Empty(after.Categories!.Items);
        Assert.Equal(seed.Store.Id, Assert.Single(after.Stores!.Items).StoreId);
        await using var verify = database.CreateContext();
        Assert.All(await verify.Set<ProductListing>().Where(value => value.ProductId == seed.Product.Id).ToArrayAsync(), value => Assert.Equal(ProductAvailability.Unavailable, value.Availability));
    }
}
