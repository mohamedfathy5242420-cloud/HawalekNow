using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Favorites;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.IntegrationTests.Fixtures.Analytics;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class MerchantAnalyticsTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task HTTP_aggregates_committed_registered_and_anonymous_events_without_exposing_individual_activity()
    {
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        await using var factory = new IdentityApiFactory(database, clock);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var legacy = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var anonymous = new AnalyticsActor(Guid.NewGuid(), true);
        var impression = new AnalyticsWrite(Guid.NewGuid(), "SearchImpression", "Product", setup.Product.Id);
        foreach (var input in new[] { impression, impression, impression with { EventId = Guid.NewGuid() },
            new(Guid.NewGuid(), "ProductView", "Product", setup.Product.Id), new(Guid.NewGuid(), "ProductView", "Product", setup.Product.Id),
            new(Guid.NewGuid(), "StoreView", "Store", setup.Store.Id),
            new(Guid.NewGuid(), "Phone", "Product", setup.Product.Id), new(Guid.NewGuid(), "Phone", "Product", setup.Product.Id),
            new(Guid.NewGuid(), "Phone", "Store", setup.Store.Id) })
            Assert.True((await AnalyticsTestData.CaptureAsync(factory, anonymous, input)).IsSuccess);
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, new(customer.Id, false),
            new(Guid.NewGuid(), "WhatsApp", "Product", setup.Product.Id))).IsSuccess);
        await MerchantAnalyticsTestData.FavoriteAsync(factory, customer.Id, setup.Product.Id, true, true);
        await MerchantAnalyticsTestData.FavoriteAsync(factory, customer.Id, setup.Product.Id, true, true);
        await MerchantAnalyticsTestData.FavoriteAsync(factory, customer.Id, setup.Product.Id, true, false);
        await MerchantAnalyticsTestData.FavoriteAsync(factory, customer.Id, setup.Product.Id, true, true);
        await MerchantAnalyticsTestData.FavoriteAsync(factory, customer.Id, setup.Store.Id, false, true);
        await MerchantAnalyticsTestData.FavoriteAsync(factory, customer.Id, setup.Store.Id, false, false);
        // An existing favorite has current state but no invented historical P08 save event.
        await using (var write = database.CreateContext())
        {
            write.Add(ProductFavorite.Create(legacy.Id, setup.Product.Id, clock.GetUtcNow().AddDays(-1)));
            await write.SaveChangesAsync();
        }
        var other = await AnalyticsTestData.ReadyAsync(database, factory);
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, anonymous,
            new(Guid.NewGuid(), "ProductView", "Product", other.Product.Id))).IsSuccess);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Owner);
        using var response = await client.GetAsync($"/api/v1/me/analytics/stores/{setup.Store.Id}?userId={other.Owner.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
        var summary = (await response.Content.ReadFromJsonAsync<StoreAnalyticsDto>())!;
        Assert.Equal(new AnalyticsCounts(2, 1, 1, 2, 1, 2, 1, 2), summary.Counts);
        Assert.Equal(2, summary.CurrentProductFavorites);
        Assert.Equal(0, summary.CurrentStoreFavorites);
        Assert.Equal(clock.GetUtcNow(), summary.AsOf);
        var body = await response.Content.ReadAsStringAsync();
        foreach (var forbidden in new[] { "actorKey", "requestId", "anonymous", "ownerId", "userId", "email", "ipAddress", "directions", "protectedPayload" })
            Assert.DoesNotContain(forbidden, body, StringComparison.OrdinalIgnoreCase);
        var page = (await client.GetFromJsonAsync<ProductAnalyticsPage>($"/api/v1/me/analytics/stores/{setup.Store.Id}/products"))!;
        var product = Assert.Single(page.Items);
        Assert.Equal(setup.Product.Id, product.ProductId);
        Assert.Equal(new AnalyticsCounts(2, 1, 0, 1, 1, 2, 0, 2), product.Counts);
        Assert.Equal(2, product.CurrentFavorites);
        Assert.Equal(1, (await MerchantAnalyticsTestData.StoreAsync(factory, other.Owner.Id, other.Store.Id)).Value.Counts.ProductViews);
    }

    [Fact]
    public async Task Stable_bounded_product_pages_include_owned_draft_hidden_and_trash_without_losing_or_repeating_rows()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        Guid hiddenId;
        Guid deletedId;
        await using (var write = database.CreateContext())
        {
            Assert.True(ProductText.TryCreate("Draft", "Details", null, out var text));
            var products = Enumerable.Range(0, 51).Select(_ => Product.Create(setup.Store.Id, text!, null, setup.Product.CreatedAt)).ToArray();
            Assert.True(products[0].SetHidden(true, "private administrative reason", DateTimeOffset.UtcNow));
            Assert.True(products[1].RequestDelete(setup.Owner.Id, DateTimeOffset.UtcNow));
            hiddenId = products[0].Id;
            deletedId = products[1].Id;
            write.AddRange(products);
            await write.SaveChangesAsync();
        }
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Owner);
        var first = (await client.GetFromJsonAsync<ProductAnalyticsPage>($"/api/v1/me/analytics/stores/{setup.Store.Id}/products?pageSize=50"))!;
        var repeated = (await client.GetFromJsonAsync<ProductAnalyticsPage>($"/api/v1/me/analytics/stores/{setup.Store.Id}/products?pageSize=50"))!;
        var second = (await client.GetFromJsonAsync<ProductAnalyticsPage>($"/api/v1/me/analytics/stores/{setup.Store.Id}/products?page=2&pageSize=50"))!;
        Assert.Equal(52, first.Total);
        Assert.Equal(50, first.Items.Count);
        Assert.Equal(first.Items.Select(value => value.ProductId), repeated.Items.Select(value => value.ProductId));
        Assert.Equal(2, second.Items.Count);
        var all = first.Items.Concat(second.Items).ToArray();
        Assert.Equal(52, all.Select(value => value.ProductId).Distinct().Count());
        Assert.True(all.Single(value => value.ProductId == hiddenId).IsHidden);
        Assert.True(all.Single(value => value.ProductId == deletedId).IsDeleted);
        Assert.All(all, value => Assert.Equal(new AnalyticsCounts(), value.Counts));
        Assert.Empty((await MerchantAnalyticsTestData.ProductsAsync(factory, setup.Owner.Id, setup.Store.Id, 3, 50)).Value.Items);
        foreach (var query in new[] { "page=0", "pageSize=51", "page=100001" })
        {
            using var invalid = await client.GetAsync($"/api/v1/me/analytics/stores/{setup.Store.Id}/products?{query}");
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
            Assert.DoesNotContain("errors", await invalid.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task HTTP_and_direct_data_access_enforce_live_roles_and_cross_merchant_ownership()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using (var anonymous = factory.CreateHttpsClient())
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync($"/api/v1/me/analytics/stores/{setup.Store.Id}")).StatusCode);
        foreach (var account in new[] { customer, setup.Admin, other })
        {
            using var client = factory.CreateHttpsClient();
            await MerchantTestAccounts.LoginAsync(client, account);
            foreach (var suffix in new[] { "", "/products" })
            {
                using var result = await client.GetAsync($"/api/v1/me/analytics/stores/{setup.Store.Id}{suffix}");
                Assert.Equal(account == other ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden, result.StatusCode);
                Assert.DoesNotContain(setup.Product.Name, await result.Content.ReadAsStringAsync());
            }
            var expected = account == other ? ErrorKind.NotFound : ErrorKind.Forbidden;
            Assert.Equal(expected, (await MerchantAnalyticsTestData.StoreAsync(factory, account.Id, setup.Store.Id)).Error!.Kind);
            Assert.Equal(expected, (await MerchantAnalyticsTestData.ProductsAsync(factory, account.Id, setup.Store.Id)).Error!.Kind);
        }
        Assert.Equal(ErrorKind.NotFound, (await MerchantAnalyticsTestData.StoreAsync(factory, setup.Owner.Id, Guid.NewGuid())).Error!.Kind);
    }

    [Theory]
    [InlineData("email")]
    [InlineData("deleted")]
    [InlineData("suspended")]
    public async Task An_existing_session_cannot_bypass_current_account_or_profile_revocation(string revocation)
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Owner);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/v1/me/analytics/stores/{setup.Store.Id}")).StatusCode);
        await using (var write = database.CreateContext())
        {
            var user = await write.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Owner.Id);
            if (revocation == "email")
                user.EmailConfirmed = false;
            else if (revocation == "deleted")
                user.MarkDeleted();
            else
                Assert.True((await write.Set<MerchantAccount>().SingleAsync(value => value.UserId == user.Id)).TrySuspend());
            await write.SaveChangesAsync();
        }
        Assert.Equal(ErrorKind.Forbidden, (await MerchantAnalyticsTestData.StoreAsync(factory, setup.Owner.Id, setup.Store.Id)).Error!.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await MerchantAnalyticsTestData.ProductsAsync(factory, setup.Owner.Id, setup.Store.Id)).Error!.Kind);
        using var rejected = await client.GetAsync($"/api/v1/me/analytics/stores/{setup.Store.Id}");
        Assert.Contains(rejected.StatusCode, new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden });
    }
}
