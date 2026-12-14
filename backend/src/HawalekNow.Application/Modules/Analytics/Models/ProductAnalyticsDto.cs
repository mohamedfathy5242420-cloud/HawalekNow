namespace HawalekNow.Application.Modules.Analytics.Models;

public sealed record ProductAnalyticsDto(Guid ProductId, string Name, string Status, bool IsHidden, bool IsDeleted,
    AnalyticsCounts Counts, long CurrentFavorites);
