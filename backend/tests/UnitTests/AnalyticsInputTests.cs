using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Modules.Analytics.Validation;
using HawalekNow.Domain.Modules.Analytics;
using HawalekNow.Infrastructure.Modules.Analytics;

namespace HawalekNow.UnitTests;

public sealed class AnalyticsInputTests
{
    [Theory]
    [InlineData("SearchImpression", "Product", true)]
    [InlineData("ProductView", "Product", true)]
    [InlineData("StoreView", "Store", true)]
    [InlineData("Phone", "Product", true)]
    [InlineData("Phone", "Store", true)]
    [InlineData("WhatsApp", "Product", true)]
    [InlineData("WhatsApp", "Store", true)]
    [InlineData("ProductView", "Store", false)]
    [InlineData("SearchImpression", "Store", false)]
    [InlineData("Directions", "Store", false)]
    [InlineData("ProductSave", "Product", false)]
    [InlineData("StoreSave", "Store", false)]
    [InlineData("1", "Product", false)]
    public void Only_supported_client_events_and_targets_are_accepted(string kind, string target, bool valid) =>
        Assert.Equal(valid, AnalyticsInput.Valid(new(Guid.NewGuid(), kind, target, Guid.NewGuid())));

    [Fact]
    public void Registered_and_anonymous_identifiers_have_separate_irreversible_namespaces()
    {
        var id = Guid.NewGuid();
        var anonymous = AnalyticsActorKey.Create(new(id, true));
        var account = AnalyticsActorKey.Create(new(id, false));
        Assert.NotEqual(anonymous, account);
        Assert.Equal(64, account.Length);
        Assert.DoesNotContain(id.ToString("N"), account, StringComparison.OrdinalIgnoreCase);
        var eventId = Guid.NewGuid();
        Assert.NotEqual(AnalyticsActorKey.CreateReceipt(anonymous, eventId), AnalyticsActorKey.CreateReceipt(account, eventId));
        Assert.NotEqual(eventId, AnalyticsActorKey.CreateReceipt(account, eventId));
        var record = AnalyticsEvent.Capture(Guid.NewGuid(), account, false, AnalyticsEventKind.ProductView,
            AnalyticsTargetKind.Product, Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow);
        Assert.True(record.Counted);
        Assert.Throws<ArgumentException>(() => AnalyticsEvent.Capture(Guid.Empty, account, false,
            AnalyticsEventKind.ProductView, AnalyticsTargetKind.Product, record.TargetId, record.StoreId, record.OccurredAt));
    }
}
