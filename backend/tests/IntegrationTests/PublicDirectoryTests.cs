using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class PublicDirectoryTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private readonly IdentityApiFactory factory = new(database);

    public Task InitializeAsync()
    {
        _ = factory.Services;
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => factory.DisposeAsync().AsTask();

    [Fact]
    public async Task Search_results_carry_the_primary_image_of_each_product()
    {
        var seed = await SearchTestData.PreciseAsync(database, factory);
        using var client = factory.CreateHttpsClient();
        var page = await client.GetFromJsonAsync<SearchPage<ProductSearchResult>>($"/api/v1/search/products?areaId={seed.Branches[0].AreaId}");
        Assert.NotNull(page);
        Assert.Equal(3, page.Items.Length);
        Assert.All(page.Items, value => Assert.Equal(Primary(seed), value.ImageId));
    }

    [Fact]
    public async Task Store_products_show_public_data_per_branch_and_follow_live_visibility()
    {
        var seed = await PublishedAsync(listings: 2);
        using var client = factory.CreateHttpsClient();
        var url = $"/api/v1/stores/{seed.Store.Id}/products";
        using (var response = await client.GetAsync(url))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            var page = (await response.Content.ReadFromJsonAsync<CatalogPage<PublicStoreProductDto>>())!;
            Assert.False(page.HasMore);
            var product = Assert.Single(page.Items);
            Assert.Equal(seed.Product.Id, product.Id);
            Assert.Equal(seed.Category.Id, product.CategoryId);
            Assert.Equal(Primary(seed), product.ImageId);
            Assert.Equal(new decimal[] { 100, 101 }, product.Listings.Select(value => value.Price).Order());
            Assert.Equal(seed.Branches.Select(value => value.Id).Order(), product.Listings.Select(value => value.BranchId).Order());
            Assert.All(product.Listings, value => Assert.Equal("Available", value.Availability));
            var json = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("rowVersion", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("thumbnailKey", json, StringComparison.OrdinalIgnoreCase);
        }

        await using (var context = database.CreateContext())
        {
            Assert.True((await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).SetHidden(true, "Directory test", DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }
        Assert.Empty((await client.GetFromJsonAsync<CatalogPage<PublicStoreProductDto>>(url))!.Items);

        await HideStoreAsync(seed.Store.Id);
        using var hidden = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Fact]
    public async Task Store_products_are_paged_and_exclude_other_stores()
    {
        var seed = await PublishedAsync();
        await PublishedAsync();
        await using (var context = database.CreateContext())
        {
            for (var index = 0; index < 2; index++)
            {
                Assert.True(ProductText.TryCreate("منتج إضافي", "وصف", null, out var text));
                var now = DateTimeOffset.UtcNow;
                var product = Product.Create(seed.Store.Id, text!, seed.Category.Id, now);
                product.AddImage(ProductPublicationTestData.Variant(), ProductPublicationTestData.Variant(), now);
                Assert.True(product.TryPublish(true, new(true, 1, true), now));
                context.Add(product);
                await context.SaveChangesAsync();
                context.Add(ProductListing.Create(product.Id, seed.Store.Id, seed.Branches[0].Id, 50, ProductAvailability.Limited, now));
                await context.SaveChangesAsync();
            }
        }
        using var client = factory.CreateHttpsClient();
        var url = $"/api/v1/stores/{seed.Store.Id}/products?pageSize=2";
        var first = (await client.GetFromJsonAsync<CatalogPage<PublicStoreProductDto>>(url))!;
        var second = (await client.GetFromJsonAsync<CatalogPage<PublicStoreProductDto>>(url + "&page=2"))!;
        Assert.True(first.HasMore);
        Assert.False(second.HasMore);
        Assert.Equal(2, first.Items.Length);
        Assert.Equal(seed.Product.Id, Assert.Single(second.Items).Id);
        Assert.Equal(3, first.Items.Concat(second.Items).Select(value => value.Id).Distinct().Count());
    }

    [Theory]
    [InlineData("account")]
    [InlineData("category")]
    [InlineData("draft")]
    [InlineData("store")]
    public async Task Site_map_lists_agree_with_the_public_pages(string change)
    {
        var seed = await PublishedAsync(listings: 2);
        using var client = factory.CreateHttpsClient();
        await AssertProductAsync(client, seed.Product.Id, true);
        Assert.True(await HasStoreAsync(client, seed.Store.Id));

        if (change == "account")
        {
            await using var context = database.CreateContext();
            Assert.True((await context.Set<MerchantAccount>().SingleAsync(value => value.Id == seed.Store.MerchantAccountId)).TrySuspend());
            await context.SaveChangesAsync();
        }
        else if (change == "category")
        {
            await using var context = database.CreateContext();
            (await context.Set<Category>().SingleAsync(value => value.Id == seed.Category.Id)).SetActive(false);
            await context.SaveChangesAsync();
        }
        else if (change == "draft")
        {
            await using var context = database.CreateContext();
            (await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).MoveToDraft(DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }
        else
        {
            await HideStoreAsync(seed.Store.Id);
        }

        await AssertProductAsync(client, seed.Product.Id, false);
        Assert.Equal(change is "category" or "draft", await HasStoreAsync(client, seed.Store.Id));
    }

    [Theory]
    [InlineData("products?pageSize=1001")]
    [InlineData("products?page=0")]
    [InlineData("stores?pageSize=0")]
    [InlineData("stores/0197f1a0-0000-7000-8000-000000000001/products?pageSize=51")]
    public async Task Invalid_pages_are_rejected(string path)
    {
        using var client = factory.CreateHttpsClient();
        using var response = await client.GetAsync("/api/v1/" + path);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<ProductPublicationSetup> PublishedAsync(int listings = 1)
    {
        var seed = await ProductPublicationTestData.CreateAsync(database, factory, listings: listings);
        await using var context = database.CreateContext();
        var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == seed.Product.Id);
        Assert.True(product.TryPublish(true, new(true, listings, true), DateTimeOffset.UtcNow));
        await context.SaveChangesAsync();
        return seed;
    }

    private async Task HideStoreAsync(Guid id)
    {
        await using var context = database.CreateContext();
        Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == id)).TryModerate(StoreModerationAction.Hide, "Directory test"));
        await context.SaveChangesAsync();
    }

    private static async Task AssertProductAsync(HttpClient client, Guid id, bool expected)
    {
        using var detail = await client.GetAsync($"/api/v1/products/{id}");
        Assert.Equal(expected ? HttpStatusCode.OK : HttpStatusCode.NotFound, detail.StatusCode);
        var page = (await client.GetFromJsonAsync<CatalogPage<PublicProductPageDto>>("/api/v1/products"))!;
        Assert.Equal(expected, page.Items.Any(value => value.Id == id));
    }

    private static async Task<bool> HasStoreAsync(HttpClient client, Guid id)
    {
        using var detail = await client.GetAsync($"/api/v1/stores/{id}");
        var page = (await client.GetFromJsonAsync<MerchantPage<PublicStorePageDto>>("/api/v1/stores"))!;
        var listed = page.Items.Any(value => value.Id == id);
        Assert.Equal(detail.StatusCode == HttpStatusCode.OK, listed);
        return listed;
    }

    private static Guid Primary(ProductPublicationSetup seed) => seed.Product.Images.Single(value => value.IsPrimary).Id;
}
