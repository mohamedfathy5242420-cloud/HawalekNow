namespace HawalekNow.Domain.Modules.Analytics;

public static class AnalyticsDeduplication
{
    public static TimeSpan? Window(AnalyticsEventKind kind) => kind switch
    {
        AnalyticsEventKind.ProductView or AnalyticsEventKind.StoreView => TimeSpan.FromMinutes(30),
        AnalyticsEventKind.Phone or AnalyticsEventKind.WhatsApp => TimeSpan.FromSeconds(10),
        AnalyticsEventKind.SearchImpression or AnalyticsEventKind.ProductSave or AnalyticsEventKind.StoreSave => null,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public static bool ShouldCount(AnalyticsEventKind kind, DateTimeOffset? lastCountedAt, DateTimeOffset now)
    {
        var window = Window(kind);
        return window is null || lastCountedAt is null || now - lastCountedAt.Value >= window.Value;
    }
}
