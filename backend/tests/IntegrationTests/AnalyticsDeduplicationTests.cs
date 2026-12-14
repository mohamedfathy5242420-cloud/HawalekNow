using System.Net;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Domain.Modules.Analytics;
using HawalekNow.Infrastructure.Modules.Analytics;
using HawalekNow.IntegrationTests.Fixtures.Analytics;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class AnalyticsDeduplicationTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    private readonly ManualTimeProvider clock = new(DateTimeOffset.UtcNow);
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task Actual_SQL_and_TimeProvider_cover_before_at_and_after_every_view_and_click_boundary()
    {
        await using var factory = new IdentityApiFactory(database, clock);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        await using (var schema = database.CreateContext())
            Assert.Equal(1, await schema.Database.SqlQueryRaw<int>("""
                SELECT CAST([has_filter] AS int) AS [Value] FROM sys.indexes
                WHERE [object_id]=OBJECT_ID(N'analytics.Events')
                  AND [name]=N'IX_Events_ActorKey_TargetKind_TargetId_Kind_OccurredAt'
                """).SingleAsync());
        foreach (var definition in new[] { ("ProductView", 1800), ("StoreView", 1800), ("Phone", 10), ("WhatsApp", 10) })
        {
            foreach (var offset in new long[] { -1, 0, 1 })
            {
                var actor = new AnalyticsActor(Guid.NewGuid(), true);
                var targetType = definition.Item1 == "StoreView" ? "Store" : "Product";
                var targetId = targetType == "Store" ? setup.Store.Id : setup.Product.Id;
                Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, new(Guid.NewGuid(), definition.Item1, targetType, targetId))).IsSuccess);
                clock.Advance(TimeSpan.FromSeconds(definition.Item2) + TimeSpan.FromTicks(offset));
                Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, new(Guid.NewGuid(), definition.Item1, targetType, targetId))).IsSuccess);
                var key = AnalyticsActorKey.Create(actor);
                await using var read = database.CreateContext();
                var rows = await read.Set<AnalyticsEvent>().Where(value => value.ActorKey == key).ToArrayAsync();
                Assert.Equal(2, rows.Length);
                Assert.Equal(offset < 0 ? 1 : 2, rows.Count(value => value.Counted));
            }
        }
    }

    [Fact]
    public async Task Concurrent_new_receipts_count_once_and_a_suppressed_receipt_never_becomes_counted_after_restart()
    {
        var actor = new AnalyticsActor(Guid.NewGuid(), true);
        var key = AnalyticsActorKey.Create(actor);
        AnalyticsWrite suppressed;
        Guid productId;
        await using (var first = new IdentityApiFactory(database, clock))
        {
            var setup = await AnalyticsTestData.ReadyAsync(database, first);
            productId = setup.Product.Id;
            var inputs = Enumerable.Range(0, 12).Select(_ => new AnalyticsWrite(Guid.NewGuid(), "ProductView", "Product", productId)).ToArray();
            var results = await Task.WhenAll(inputs.Select(input => AnalyticsTestData.CaptureAsync(first, actor, input)));
            Assert.All(results, result => Assert.True(result.IsSuccess));
            await using var read = database.CreateContext();
            var rows = await read.Set<AnalyticsEvent>().Where(value => value.ActorKey == key).ToArrayAsync();
            Assert.Equal(12, rows.Length);
            Assert.Single(rows, value => value.Counted);
            var receipt = rows.First(value => !value.Counted).RequestId;
            suppressed = inputs.Single(value => AnalyticsActorKey.CreateReceipt(key, value.EventId) == receipt);
        }
        clock.Advance(TimeSpan.FromMinutes(31));
        await using var restarted = new IdentityApiFactory(database, clock);
        Assert.True((await AnalyticsTestData.CaptureAsync(restarted, actor, suppressed)).IsSuccess);
        Assert.True((await AnalyticsTestData.CaptureAsync(restarted, actor, suppressed with { EventId = Guid.NewGuid() })).IsSuccess);
        await using var verify = database.CreateContext();
        var persisted = await verify.Set<AnalyticsEvent>().Where(value => value.ActorKey == key).ToArrayAsync();
        Assert.Equal(13, persisted.Length);
        Assert.Equal(2, persisted.Count(value => value.Counted));
        Assert.False(persisted.Single(value => value.RequestId == AnalyticsActorKey.CreateReceipt(key, suppressed.EventId)).Counted);
    }

    [Fact]
    public async Task Persistent_protected_cookie_and_SQL_window_survive_an_actual_HTTP_host_restart()
    {
        var cookies = new CookieContainer();
        var settings = new Dictionary<string, string?>
        {
            ["Security:KeyRingPath"] = Path.Combine(Path.GetTempPath(), "HawalekNow-P08-Keys-" + Guid.NewGuid().ToString("N"))
        };
        Guid productId;
        await using (var first = new IdentityApiFactory(database, clock, settings: settings, ephemeralProtection: false))
        {
            var setup = await AnalyticsTestData.ReadyAsync(database, first);
            productId = setup.Product.Id;
            using var browser = new HttpClient(new CookieContainerHandler(cookies) { InnerHandler = first.Server.CreateHandler() }) { BaseAddress = new Uri("https://localhost") };
            using var identity = await browser.GetAsync("/api/v1/analytics/visitor");
            Assert.Equal(HttpStatusCode.NoContent, identity.StatusCode);
            using var captured = await browser.PostBrowserJsonAsync("/api/v1/analytics/events", new AnalyticsWrite(Guid.NewGuid(), "ProductView", "Product", productId));
            Assert.Equal(HttpStatusCode.NoContent, captured.StatusCode);
        }
        clock.Advance(TimeSpan.FromMinutes(1));
        await using (var second = new IdentityApiFactory(database, clock, settings: settings, ephemeralProtection: false))
        {
            using var browser = new HttpClient(new CookieContainerHandler(cookies) { InnerHandler = second.Server.CreateHandler() }) { BaseAddress = new Uri("https://localhost") };
            using var captured = await browser.PostBrowserJsonAsync("/api/v1/analytics/events", new AnalyticsWrite(Guid.NewGuid(), "ProductView", "Product", productId));
            Assert.Equal(HttpStatusCode.NoContent, captured.StatusCode);
        }
        await using var read = database.CreateContext();
        var rows = await read.Set<AnalyticsEvent>().ToArrayAsync();
        Assert.Equal(2, rows.Length);
        Assert.Single(rows, value => value.Counted);
        Assert.Single(rows.Select(value => value.ActorKey).Distinct());
    }

    [Fact]
    public async Task A_suppressed_view_does_not_extend_the_window_and_distinct_search_exposures_are_counted()
    {
        await using var factory = new IdentityApiFactory(database, clock);
        var setup = await AnalyticsTestData.ReadyAsync(database, factory);
        var actor = new AnalyticsActor(Guid.NewGuid(), true);
        var view = new AnalyticsWrite(Guid.NewGuid(), "ProductView", "Product", setup.Product.Id);
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, view)).IsSuccess);
        clock.Advance(TimeSpan.FromMinutes(29));
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, view with { EventId = Guid.NewGuid() })).IsSuccess);
        clock.Advance(TimeSpan.FromMinutes(1));
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, view with { EventId = Guid.NewGuid() })).IsSuccess);
        var impression = view with { EventId = Guid.NewGuid(), EventType = "SearchImpression" };
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, impression)).IsSuccess);
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, impression)).IsSuccess);
        Assert.True((await AnalyticsTestData.CaptureAsync(factory, actor, impression with { EventId = Guid.NewGuid() })).IsSuccess);
        await using var read = database.CreateContext();
        Assert.Equal(2, await read.Set<AnalyticsEvent>().CountAsync(value => value.Kind == AnalyticsEventKind.ProductView && value.Counted));
        Assert.Equal(1, await read.Set<AnalyticsEvent>().CountAsync(value => value.Kind == AnalyticsEventKind.ProductView && !value.Counted));
        Assert.Equal(2, await read.Set<AnalyticsEvent>().CountAsync(value => value.Kind == AnalyticsEventKind.SearchImpression && value.Counted));
    }
}
