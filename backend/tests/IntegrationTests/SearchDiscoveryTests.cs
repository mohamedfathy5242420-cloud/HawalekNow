using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchDiscoveryTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Tabs_are_distinct_and_product_branches_keep_their_live_price_availability_and_distance()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            var listings = await context.Set<ProductListing>().Where(value => value.ProductId == seed.Product.Id).ToArrayAsync();
            listings.Single(value => value.BranchId == seed.Branches[0].Id).Update(125, ProductAvailability.Available, DateTimeOffset.UtcNow);
            listings.Single(value => value.BranchId == seed.Branches[1].Id).Update(250, ProductAvailability.Limited, DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }
        var options = new SearchOptions(Latitude: 0, Longitude: 0, CategoryId: seed.Category.Id);
        using (var scope = factory.Services.CreateScope())
        {
            var result = await scope.ServiceProvider.GetRequiredService<ISearchService>().DiscoverAsync(options, CancellationToken.None);
            Assert.True(result.IsSuccess);
            Assert.Equal("Precise", result.Value.Scope.Mode);
            Assert.Equal(1000, result.Value.Scope.RadiusMeters);
            var products = result.Value.Products!.Items;
            Assert.Equal(2, products.Length);
            Assert.All(products, value => Assert.Equal(seed.Product.Id, value.ProductId));
            Assert.Equal(2, products.Select(value => value.ListingId).Distinct().Count());
            Assert.Equal(new decimal[] { 125, 250 }, products.Select(value => value.Price));
            Assert.Equal(new[] { "Available", "Limited" }, products.Select(value => value.Availability));
            Assert.True(products[0].DistanceMeters < products[1].DistanceMeters);
            var store = Assert.Single(result.Value.Stores!.Items);
            Assert.Equal(seed.Store.Id, store.StoreId);
            Assert.Equal(2, store.BranchCount);
            Assert.Equal(products[0].DistanceMeters, store.DistanceMeters);
            Assert.Equal(seed.Category.Id, Assert.Single(result.Value.Categories!.Items).CategoryId);
        }
        await using (var context = database.CreateContext())
        {
            Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == seed.Store.Id)).TryModerate(StoreModerationAction.Hide, "Delayed projection test"));
            await context.SaveChangesAsync();
        }
        using var after = factory.Services.CreateScope();
        var hidden = await after.ServiceProvider.GetRequiredService<ISearchService>().DiscoverAsync(options, CancellationToken.None);
        Assert.True(hidden.IsSuccess);
        Assert.Empty(hidden.Value.Products!.Items);
        Assert.Empty(hidden.Value.Stores!.Items);
        Assert.Empty(hidden.Value.Categories!.Items);
    }

    [Fact]
    public async Task HTTP_language_tabs_category_descendants_and_manual_scope_have_explicit_contracts()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        Guid parentId;
        await using (var context = database.CreateContext())
        {
            var parent = Category.Create(seed.Store.ActivityId, null, "ملابس", "Clothing");
            context.Add(parent);
            parentId = parent.Id;
            (await context.Set<Category>().SingleAsync(value => value.Id == seed.Category.Id)).SetParent(parentId);
            var store = await context.Set<Store>().SingleAsync(value => value.Id == seed.Store.Id);
            context.Entry(store).Property(value => value.Name).CurrentValue = "Cotton Shop";
            await context.SaveChangesAsync();
        }
        using (var scope = factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
            await FullTextProbe.WaitAsync(scope.ServiceProvider.GetRequiredService<HawalekDbContext>(), "\"cotton\"", 2);
        }
        using var client = factory.CreateHttpsClient();
        var area = seed.Branches[0].AreaId;
        using (var response = await client.GetAsync($"/api/v1/search?areaId={area}&text=cotton"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await response.Content.ReadFromJsonAsync<SearchResponse>();
            Assert.NotNull(result);
            Assert.Equal(3, result.Products!.Items.Length);
            Assert.Equal("Cotton Shop", Assert.Single(result.Stores!.Items).Name);
            Assert.Empty(result.Categories!.Items);
            var json = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("distanceMeters", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("radiusMeters", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("ownerUserId", json, StringComparison.OrdinalIgnoreCase);
        }
        var arabic = Uri.EscapeDataString("ملابس");
        using (var response = await client.GetAsync($"/api/v1/search?areaId={area}&text={arabic}&kind=Categories"))
        {
            var result = await response.Content.ReadFromJsonAsync<SearchResponse>();
            Assert.NotNull(result);
            Assert.Null(result.Products);
            Assert.Null(result.Stores);
            Assert.Contains(result.Categories!.Items, value => value.CategoryId == parentId && value.NameEn == "Clothing");
        }
        using (var descendants = await client.GetAsync($"/api/v1/search/products?areaId={area}&categoryId={parentId}"))
        {
            var page = await descendants.Content.ReadFromJsonAsync<SearchPage<ProductSearchResult>>();
            Assert.NotNull(page);
            Assert.Equal(3, page.Items.Length);
            Assert.All(page.Items, value => Assert.Equal(seed.Category.Id, value.CategoryId));
        }
        foreach (var query in new[] { "kind=Stores&sort=PriceAscending", "kind=Categories&sort=PriceDescending", "kind=Unknown" })
        {
            using var response = await client.GetAsync($"/api/v1/search?areaId={area}&{query}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }

    [Fact]
    public async Task Eligible_store_with_no_published_products_remains_discoverable_in_its_own_tab()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            (await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).MoveToDraft(DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
        var result = await scope.ServiceProvider.GetRequiredService<ISearchService>().DiscoverAsync(new(AreaId: seed.Branches[0].AreaId), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Products!.Items);
        Assert.Equal(seed.Store.Id, Assert.Single(result.Value.Stores!.Items).StoreId);
        Assert.Empty(result.Value.Categories!.Items);
    }
}
