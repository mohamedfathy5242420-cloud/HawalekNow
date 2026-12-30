using System.Net;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Analytics;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Favorites;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Analytics;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class AnalyticsCaptureTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task HTTP_protected_visitor_then_account_keeps_anonymous_history_separate_and_rejects_identity_fields()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        using var client = factory.CreateHttpsClient();
        var input = new AnalyticsWrite(Guid.NewGuid(), "ProductView", "Product", setup.Product.Id);
        using (var absent = await client.PostBrowserJsonAsync("/api/v1/analytics/events", input))
            Assert.Equal(HttpStatusCode.BadRequest, absent.StatusCode);
        using (var bootstrap = await client.GetAsync("/api/v1/analytics/visitor"))
        {
            Assert.Equal(HttpStatusCode.NoContent, bootstrap.StatusCode);
            var cookie = Assert.Single(bootstrap.Headers.GetValues("Set-Cookie"), value => value.StartsWith(BrowserSecurity.AnalyticsCookie + "=", StringComparison.Ordinal));
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("no-store", bootstrap.Headers.CacheControl!.ToString());
        }
        using (var captured = await client.PostBrowserJsonAsync("/api/v1/analytics/events", input))
            Assert.Equal(HttpStatusCode.NoContent, captured.StatusCode);
        string anonymousKey;
        await using (var read = database.CreateContext())
        {
            var row = await read.Set<AnalyticsEvent>().SingleAsync();
            Assert.True(row.Anonymous);
            anonymousKey = row.ActorKey;
        }
        using (var publicPage = await client.GetAsync($"/api/v1/products/{setup.Product.Id}"))
            Assert.Equal(HttpStatusCode.OK, publicPage.StatusCode);
        await using (var unchanged = database.CreateContext())
            Assert.Single(await unchanged.Set<AnalyticsEvent>().ToArrayAsync());
        var username = "p08" + Guid.NewGuid().ToString("N");
        var email = username + "@example.invalid";
        var password = "Test-only-" + Guid.NewGuid().ToString("N");
        using (var registration = await client.PostBrowserJsonAsync("/api/v1/identity/customers/register", new { username, email, password, acceptTerms = true }))
            Assert.Equal(HttpStatusCode.NoContent, registration.StatusCode);
        using (var requested = await client.PostBrowserJsonAsync("/api/v1/identity/email/request", new { accountType = "Customer", email }))
            Assert.Equal(HttpStatusCode.NoContent, requested.StatusCode);
        Guid customerId;
        EmailOtpPayload verification;
        await using (var read = database.CreateContext())
        {
            customerId = await read.Set<ApplicationUser>().Where(value => value.Email == email).Select(value => value.Id).SingleAsync();
            var message = await read.Set<OutboxMessage>().SingleAsync(value => value.Kind == EmailOtpHandler.MessageKind && value.SubjectId == customerId);
            verification = factory.Services.GetRequiredService<PayloadProtection>().Unprotect<EmailOtpPayload>(EmailOtpHandler.MessageKind, message.ProtectedPayload);
        }
        using (var verified = await client.PostBrowserJsonAsync("/api/v1/identity/email/verify", new { accountType = "Customer", email, code = verification.Code }))
            Assert.Equal(HttpStatusCode.NoContent, verified.StatusCode);
        using (var login = await client.PostBrowserJsonAsync("/api/v1/identity/login", new { accountType = "Customer", identifier = email, password }))
        {
            Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
            Assert.Contains(login.Headers.GetValues("Set-Cookie"), value => value.StartsWith(BrowserSecurity.AnalyticsCookie + "=", StringComparison.Ordinal));
        }
        // Even reusing the same untrusted EventId after the principal changes leaves no shared receipt.
        using (var registered = await client.PostBrowserJsonAsync("/api/v1/analytics/events", input))
            Assert.Equal(HttpStatusCode.NoContent, registered.StatusCode);
        using (var spoofed = await client.PostBrowserJsonAsync("/api/v1/analytics/events", new
        {
            eventId = Guid.NewGuid(),
            eventType = "ProductView",
            targetType = "Product",
            targetId = setup.Product.Id,
            userId = setup.Owner.Id,
            merchantId = Guid.NewGuid()
        }))
        {
            Assert.Equal(HttpStatusCode.BadRequest, spoofed.StatusCode);
            var problem = await spoofed.Content.ReadAsStringAsync();
            Assert.DoesNotContain("errors", problem, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(setup.Owner.Id.ToString(), problem);
        }
        await using var verify = database.CreateContext();
        var rows = await verify.Set<AnalyticsEvent>().ToArrayAsync();
        Assert.Equal(2, rows.Length);
        Assert.Equal(anonymousKey, Assert.Single(rows, value => value.Anonymous).ActorKey);
        Assert.Equal(AnalyticsActorKey.Create(new(customerId, false)), Assert.Single(rows, value => !value.Anonymous).ActorKey);
        Assert.NotEqual(anonymousKey, rows.Single(value => !value.Anonymous).ActorKey);
        Assert.Equal(2, rows.Select(value => value.RequestId).Distinct().Count());
        Assert.All(rows, value => Assert.NotEqual(input.EventId, value.RequestId));
    }

    [Fact]
    public async Task Stable_request_id_is_durable_and_live_target_eligibility_and_owner_exclusion_apply()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var actor = new AnalyticsActor(Guid.NewGuid(), true);
        var input = new AnalyticsWrite(Guid.NewGuid(), "SearchImpression", "Product", setup.Product.Id);
        var results = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => AnalyticsTestData.CaptureAsync(factory, actor, input)));
        Assert.All(results, value => Assert.True(value.IsSuccess));
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, new(setup.Owner.Id, false), input with { EventId = Guid.NewGuid() })).IsSuccess);
        Assert.Equal(ErrorKind.Conflict, (await AnalyticsTestData.CaptureAsync(factory, actor, input with { EventType = "ProductView" })).Error!.Kind);
        await using (var read = database.CreateContext())
        {
            Assert.Single(await read.Set<AnalyticsEvent>().ToArrayAsync());
            var product = await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id);
            Assert.True(product.SetHidden(true, "reviewed hide", DateTimeOffset.UtcNow));
            await read.SaveChangesAsync();
        }
        Assert.Equal(ErrorKind.NotFound, (await AnalyticsTestData.CaptureAsync(factory, actor, input with { EventId = Guid.NewGuid() })).Error!.Kind);
        await using var verify = database.CreateContext();
        Assert.Single(await verify.Set<AnalyticsEvent>().ToArrayAsync());
    }

    [Fact]
    public async Task Favorite_saves_count_only_actual_additions_and_repeat_after_removal_is_a_new_save()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var results = await Task.WhenAll(Enumerable.Range(0, 5).Select(async _ =>
        {
            await using var scope = factory.Services.CreateAsyncScope();
            return await scope.ServiceProvider.GetRequiredService<IFavoriteService>().SetProductAsync(customer.Id, setup.Product.Id, true, default);
        }));
        Assert.All(results, value => Assert.True(value.IsSuccess));
        await using var serviceScope = factory.Services.CreateAsyncScope();
        var service = serviceScope.ServiceProvider.GetRequiredService<IFavoriteService>();
        Assert.True((await service.SetStoreAsync(customer.Id, setup.Store.Id, true, default)).IsSuccess);
        Assert.True((await service.SetStoreAsync(customer.Id, setup.Store.Id, true, default)).IsSuccess);
        Assert.True((await service.SetProductAsync(customer.Id, setup.Product.Id, false, default)).IsSuccess);
        Assert.True((await service.SetProductAsync(customer.Id, setup.Product.Id, true, default)).IsSuccess);
        await using var read = database.CreateContext();
        Assert.Equal(2, await read.Set<AnalyticsEvent>().CountAsync(value => value.Kind == AnalyticsEventKind.ProductSave && value.Counted));
        Assert.Equal(1, await read.Set<AnalyticsEvent>().CountAsync(value => value.Kind == AnalyticsEventKind.StoreSave && value.Counted));
        Assert.Equal(1, await read.Set<ProductFavorite>().CountAsync());
        Assert.Equal(1, await read.Set<StoreFavorite>().CountAsync());
    }

    [Fact]
    public async Task Favorite_and_analytics_both_rollback_after_the_actual_SQL_save()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var failure = new RejectFavoriteCommit();
        await using var failing = new IdentityApiFactory(database, configure: services => services.AddDbContext<HawalekDbContext>(options => options.AddInterceptors(failure)));
        await using (var scope = failing.Services.CreateAsyncScope())
        {
            var result = await scope.ServiceProvider.GetRequiredService<IFavoriteService>().SetProductAsync(customer.Id, setup.Product.Id, true, default);
            Assert.Equal(ErrorKind.Conflict, result.Error!.Kind);
        }
        Assert.Equal(1, failure.ActualSaves);
        await using var read = database.CreateContext();
        Assert.False(await read.Set<ProductFavorite>().AnyAsync());
        Assert.False(await read.Set<AnalyticsEvent>().AnyAsync());
    }

    [Fact]
    public async Task Bot_and_directions_and_client_favorite_events_do_not_enter_merchant_metrics()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.TryAddWithoutValidation("Cookie", BrowserSecurity.AnalyticsCookie + "=invalid-protected-cookie");
        using var bootstrap = await client.GetAsync("/api/v1/analytics/visitor");
        Assert.Equal(HttpStatusCode.NoContent, bootstrap.StatusCode);
        client.DefaultRequestHeaders.Remove("Cookie");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("KnownCrawler/1.0");
        using (var bot = await client.PostBrowserJsonAsync("/api/v1/analytics/events", new AnalyticsWrite(Guid.NewGuid(), "ProductView", "Product", setup.Product.Id)))
            Assert.Equal(HttpStatusCode.NoContent, bot.StatusCode);
        client.DefaultRequestHeaders.UserAgent.Clear();
        foreach (var kind in new[] { "Directions", "ProductSave", "StoreSave" })
        {
            using var rejected = await client.PostBrowserJsonAsync("/api/v1/analytics/events", new AnalyticsWrite(Guid.NewGuid(), kind, "Product", setup.Product.Id));
            Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        }
        await using var read = database.CreateContext();
        Assert.False(await read.Set<AnalyticsEvent>().AnyAsync());
    }

    [Fact]
    public async Task Every_approved_interaction_resolves_the_store_from_current_owned_contracts()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var actor = new AnalyticsActor(Guid.NewGuid(), true);
        foreach (var item in new[]
        {
            ("SearchImpression", "Product", setup.Product.Id), ("ProductView", "Product", setup.Product.Id),
            ("StoreView", "Store", setup.Store.Id), ("Phone", "Product", setup.Product.Id),
            ("Phone", "Store", setup.Store.Id), ("WhatsApp", "Product", setup.Product.Id), ("WhatsApp", "Store", setup.Store.Id)
        })
            Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, new(Guid.NewGuid(), item.Item1, item.Item2, item.Item3))).IsSuccess);
        await using var read = database.CreateContext();
        var rows = await read.Set<AnalyticsEvent>().ToArrayAsync();
        Assert.Equal(7, rows.Length);
        Assert.All(rows, value => { Assert.Equal(setup.Store.Id, value.StoreId); Assert.Equal(AnalyticsActorKey.Create(actor), value.ActorKey); });
        Assert.Equal(2, rows.Count(value => value.Kind == AnalyticsEventKind.Phone));
        Assert.Equal(2, rows.Count(value => value.Kind == AnalyticsEventKind.WhatsApp));
    }

    [Fact]
    public async Task Unconfirmed_customer_events_are_captured_while_unconfirmed_merchants_are_refused()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer, false);
        var merchant = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant, false);
        var input = new AnalyticsWrite(Guid.NewGuid(), "ProductView", "Product", setup.Product.Id);
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, new(customer.Id, false), input)).IsSuccess);
        Assert.Equal(ErrorKind.Forbidden, (await AnalyticsTestData.CaptureAsync(factory, new(merchant.Id, false), input)).Error!.Kind);
        await using var read = database.CreateContext();
        var row = Assert.Single(await read.Set<AnalyticsEvent>().ToArrayAsync());
        Assert.Equal(AnalyticsActorKey.Create(new(customer.Id, false)), row.ActorKey);
    }

    [Fact]
    public async Task Revoked_registered_accounts_cannot_fall_back_to_anonymous_capture_in_direct_access()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        await using (var mutation = database.CreateContext())
        {
            var account = await mutation.Set<HawalekNow.Infrastructure.Modules.Identity.ApplicationUser>().SingleAsync(value => value.Id == customer.Id);
            account.MarkDeleted();
            await mutation.SaveChangesAsync();
        }
        var result = await AnalyticsTestData.CaptureAsync(factory, new(customer.Id, false), new(Guid.NewGuid(), "ProductView", "Product", setup.Product.Id));
        Assert.Equal(ErrorKind.Forbidden, result.Error!.Kind);
        await using var read = database.CreateContext();
        Assert.False(await read.Set<AnalyticsEvent>().AnyAsync());
    }
}
