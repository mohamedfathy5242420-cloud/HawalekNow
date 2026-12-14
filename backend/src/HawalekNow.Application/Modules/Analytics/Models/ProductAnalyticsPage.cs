namespace HawalekNow.Application.Modules.Analytics.Models;

public sealed record ProductAnalyticsPage(Guid StoreId, IReadOnlyList<ProductAnalyticsDto> Items,
    int Page, int PageSize, long Total, DateTimeOffset AsOf);
