namespace HawalekNow.Application.Modules.Analytics.Models;

public sealed record StoreAnalyticsDto(Guid StoreId, AnalyticsCounts Counts,
    long CurrentProductFavorites, long CurrentStoreFavorites, DateTimeOffset AsOf);
