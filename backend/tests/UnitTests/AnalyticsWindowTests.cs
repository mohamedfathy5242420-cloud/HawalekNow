using HawalekNow.Domain.Modules.Analytics;

namespace HawalekNow.UnitTests;

public sealed class AnalyticsWindowTests
{
    [Theory]
    [InlineData(AnalyticsEventKind.ProductView, 1800)]
    [InlineData(AnalyticsEventKind.StoreView, 1800)]
    [InlineData(AnalyticsEventKind.Phone, 10)]
    [InlineData(AnalyticsEventKind.WhatsApp, 10)]
    public void Window_is_half_open_and_clock_rollback_does_not_inflate_counts(AnalyticsEventKind kind, int seconds)
    {
        var first = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
        Assert.True(AnalyticsDeduplication.ShouldCount(kind, null, first));
        Assert.False(AnalyticsDeduplication.ShouldCount(kind, first, first.AddSeconds(seconds).AddTicks(-1)));
        Assert.True(AnalyticsDeduplication.ShouldCount(kind, first, first.AddSeconds(seconds)));
        Assert.True(AnalyticsDeduplication.ShouldCount(kind, first, first.AddSeconds(seconds).AddTicks(1)));
        Assert.False(AnalyticsDeduplication.ShouldCount(kind, first, first.AddSeconds(-1)));
    }

    [Theory]
    [InlineData(AnalyticsEventKind.SearchImpression)]
    [InlineData(AnalyticsEventKind.ProductSave)]
    [InlineData(AnalyticsEventKind.StoreSave)]
    public void Impressions_use_exposure_receipts_and_saves_use_actual_state_instead_of_a_view_window(AnalyticsEventKind kind)
    {
        var now = DateTimeOffset.UtcNow;
        Assert.True(AnalyticsDeduplication.ShouldCount(kind, now, now));
        Assert.Null(AnalyticsDeduplication.Window(kind));
    }
}
