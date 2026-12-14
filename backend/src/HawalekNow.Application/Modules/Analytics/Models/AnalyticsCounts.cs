namespace HawalekNow.Application.Modules.Analytics.Models;

public sealed record AnalyticsCounts(long SearchImpressions = 0, long ProductViews = 0, long StoreViews = 0,
    long PhoneClicks = 0, long WhatsAppClicks = 0, long ProductSaves = 0, long StoreSaves = 0, long SuppressedReports = 0);
