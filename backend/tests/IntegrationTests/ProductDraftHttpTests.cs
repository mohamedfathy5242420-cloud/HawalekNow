using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class ProductDraftHttpTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private readonly string root = StoreTestData.Root();
    private readonly ManualTimeProvider clock = new(TimeProvider.System.GetUtcNow());
    private IdentityApiFactory factory = null!;
    public Task InitializeAsync()
    {
        factory = new(database, clock, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        _ = factory.Services;
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => factory.DisposeAsync().AsTask();
    private async Task<Guid> StoreAsync(MerchantTestAccount owner) => (await StoreTestData.CreateAsync(database, owner, new LocalFileStorage(root, clock))).Id;
    private static async Task<HttpResponseMessage> PutAsync(HttpClient client, string route, object value, bool csrf = true)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, route)
        {
            Content = JsonContent.Create(value)
        };
        if (csrf)
            await BrowserRequests.AddCsrfAsync(client, request);
        return await client.SendAsync(request);
    }

    private static async Task<ProductDto> CreateAsync(HttpClient client, Guid storeId)
    {
        using var response = await client.PostBrowserJsonAsync($"/api/v1/merchants/stores/{storeId}/products", new { name = "منتج Mixed", details = "س", notes = "خامة", status = "Published", actorId = Guid.NewGuid(), storeId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ProductDto>())!;
    }

    private async Task<Guid> BranchAsync(Guid storeId)
    {
        var path = await BranchTestData.PathAsync(database);
        Assert.True(BranchDetails.TryCreate("Branch", "فرع", "عنوان ثابت", path.Governorate, path.City, path.Area, 30, 31, null, null, true, out var details));
        var branch = MerchantBranch.Create(storeId, details!, WeeklyHours.AllClosed);
        await using var context = database.CreateContext();
        context.Add(branch);
        await context.SaveChangesAsync();
        return branch.Id;
    }

    [Fact]
    public async Task Pending_owner_creates_edits_and_reads_private_draft_and_stale_version_returns_409()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var storeId = await StoreAsync(owner);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, owner);
        var product = await CreateAsync(client, storeId);
        Assert.Equal("Draft", product.Status);
        Assert.Equal(storeId, product.StoreId);
        Assert.Equal("س", product.Details);
        Assert.Empty(product.Images);
        Assert.Empty(product.Listings);
        var version = product.RowVersion;
        using (var response = await PutAsync(client, $"/api/v1/merchants/products/{product.Id}", new ProductUpdateWrite(version, product.Name, product.Details, product.Notes)))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
            Assert.NotEqual(version, product.RowVersion);
            Assert.Equal(clock.GetUtcNow(), product.LastUpdatedAt);
        }

        using (var response = await PutAsync(client, $"/api/v1/merchants/products/{product.Id}", new ProductUpdateWrite(version, "stale", "details")))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using (var response = await client.GetAsync($"/api/v1/merchants/products/{product.Id}"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            var json = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("displayKey", json);
            Assert.DoesNotContain("thumbnailKey", json);
        }

        using var guest = factory.CreateHttpsClient();
        using (var response = await guest.GetAsync($"/api/v1/products/{product.Id}"))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await using var read = database.CreateContext();
        Assert.Equal(2, await read.Set<AuditEntry>().CountAsync(value => value.TargetId == product.Id));
    }

    [Fact]
    public async Task Ownership_role_cookie_and_CSRF_remain_enforced_on_real_HTTP_routes()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var storeId = await StoreAsync(owner);
        using var first = factory.CreateHttpsClient();
        using var second = factory.CreateHttpsClient();
        using var buyer = factory.CreateHttpsClient();
        using var guest = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(first, owner);
        await MerchantTestAccounts.LoginAsync(second, other);
        await MerchantTestAccounts.LoginAsync(buyer, customer);
        var product = await CreateAsync(first, storeId);
        var route = $"/api/v1/merchants/products/{product.Id}";
        using (var response = await guest.GetAsync(route))
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using (var response = await buyer.GetAsync(route))
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        using (var response = await second.GetAsync(route))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await second.PostBrowserJsonAsync($"/api/v1/merchants/stores/{storeId}/products", new ProductCreateWrite("forged", "details")))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await PutAsync(second, route, new ProductUpdateWrite(product.RowVersion, "forged", "details")))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await PutAsync(first, route, new ProductUpdateWrite(product.RowVersion, "no csrf", "details"), false))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using (var response = await PutAsync(first, "http://localhost" + route, new ProductUpdateWrite(product.RowVersion, "insecure", "details")))
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Invalid_text_category_activity_or_inactive_ancestor_does_not_create_product_or_audit()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var storeId = await StoreAsync(owner);
        Guid rootId;
        Guid leafId;
        Guid foreignCategory;
        await using (var context = database.CreateContext())
        {
            var store = await context.Set<Store>().SingleAsync(value => value.Id == storeId);
            var rootCategory = Category.Create(store.ActivityId, null, "غير متاح", "Unavailable", false);
            var leaf = Category.Create(store.ActivityId, rootCategory.Id, "ابن", "Child");
            var foreign = Activity.Create("نشاط " + Guid.NewGuid(), "Activity " + Guid.NewGuid());
            var category = Category.Create(foreign.Id, null, "مختلف", "Other");
            context.AddRange(rootCategory, leaf, foreign, category);
            await context.SaveChangesAsync();
            rootId = rootCategory.Id;
            leafId = leaf.Id;
            foreignCategory = category.Id;
        }

        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, owner);
        foreach (var write in new[]
        {
            new ProductCreateWrite("", "details"),
            new ProductCreateWrite("name", " "),
            new ProductCreateWrite("name", "details", CategoryId: rootId),
            new ProductCreateWrite("name", "details", CategoryId: leafId),
            new ProductCreateWrite("name", "details", CategoryId: foreignCategory),
            new ProductCreateWrite("name", "details", CategoryId: Guid.NewGuid())
        }

        )
        {
            using var response = await client.PostBrowserJsonAsync($"/api/v1/merchants/stores/{storeId}/products", write);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        await using var read = database.CreateContext();
        Assert.False(await read.Set<Product>().AnyAsync(value => value.StoreId == storeId));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.ActorId == owner.Id && value.TargetKind == "Product"));
    }

    [Fact]
    public async Task Draft_listing_validates_branch_price_and_versions_and_touches_both_rows_with_frozen_clock()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var storeId = await StoreAsync(owner);
        var otherStore = await StoreAsync(other);
        var branchId = await BranchAsync(storeId);
        var foreignBranch = await BranchAsync(otherStore);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, owner);
        var product = await CreateAsync(client, storeId);
        var route = $"/api/v1/merchants/products/{product.Id}/listings/{branchId}";
        foreach (var write in new[]
        {
            new ProductListingWrite(product.RowVersion, null, "Available"),
            new ProductListingWrite(product.RowVersion, 1.001m, "Available"),
            new ProductListingWrite(product.RowVersion, 10, "1")
        }

        )
        {
            using var response = await PutAsync(client, route, write);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        using (var response = await PutAsync(client, $"/api/v1/merchants/products/{product.Id}/listings/{foreignBranch}", new ProductListingWrite(product.RowVersion, 10, "Available")))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using (var response = await PutAsync(client, route, new ProductListingWrite(product.RowVersion, 0, "Available")))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        var listing = Assert.Single(product.Listings);
        var productVersion = product.RowVersion;
        using (var response = await PutAsync(client, route, new ProductListingWrite(productVersion, 0, "Available")))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using (var response = await PutAsync(client, route, new ProductListingWrite(productVersion, 0, "Available", listing.RowVersion)))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var updated = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
            Assert.NotEqual(productVersion, updated.RowVersion);
            Assert.NotEqual(listing.RowVersion, Assert.Single(updated.Listings).RowVersion);
            Assert.Equal(clock.GetUtcNow(), updated.LastUpdatedAt);
        }

        using (var response = await PutAsync(client, route, new ProductListingWrite(productVersion, 10, "Limited", listing.RowVersion)))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Live_store_suspension_blocks_draft_mutation_after_cookie_login()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var storeId = await StoreAsync(owner);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, owner);
        var product = await CreateAsync(client, storeId);
        await using (var context = database.CreateContext())
        {
            var store = await context.Set<Store>().SingleAsync(value => value.Id == storeId);
            Assert.True(store.TryModerate(StoreModerationAction.Suspend, "اختبار تعليق حي"));
            await context.SaveChangesAsync();
        }

        using var response = await PutAsync(client, $"/api/v1/merchants/products/{product.Id}", new ProductUpdateWrite(product.RowVersion, "blocked", "details"));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        await using var read = database.CreateContext();
        Assert.NotEqual("blocked", (await read.Set<Product>().SingleAsync(value => value.Id == product.Id)).Name);
    }

    [Fact]
    public async Task Concurrent_HTTP_edits_with_the_same_version_allow_one_change_and_one_audit()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var storeId = await StoreAsync(owner);
        using var first = factory.CreateHttpsClient();
        using var second = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(first, owner);
        await MerchantTestAccounts.LoginAsync(second, owner);
        var product = await CreateAsync(first, storeId);
        var route = $"/api/v1/merchants/products/{product.Id}";
        var results = await Task.WhenAll(PutAsync(first, route, new ProductUpdateWrite(product.RowVersion, "first", "details")), PutAsync(second, route, new ProductUpdateWrite(product.RowVersion, "second", "details")));
        try
        {
            Assert.Single(results, value => value.StatusCode == HttpStatusCode.OK);
            Assert.Single(results, value => value.StatusCode == HttpStatusCode.Conflict);
        }
        finally
        {
            foreach (var response in results)
                response.Dispose();
        }

        await using var read = database.CreateContext();
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == product.Id && value.Operation == "Product.EditDraft").ToArrayAsync());
    }
}
