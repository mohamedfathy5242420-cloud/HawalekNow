using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Domain.Modules.Analytics;

namespace HawalekNow.Application.Modules.Analytics.Validation;

public static class AnalyticsInput
{
    public static bool Valid(AnalyticsWrite? value) => value is not null && value.EventId != Guid.Empty && value.TargetId != Guid.Empty &&
        TryKinds(value.EventType, value.TargetType, out _, out _);

    public static bool TryKinds(string? eventType, string? targetType, out AnalyticsEventKind kind, out AnalyticsTargetKind target)
    {
        kind = default;
        target = default;
        return eventType is "SearchImpression" or "ProductView" or "StoreView" or "Phone" or "WhatsApp" &&
            targetType is "Product" or "Store" && Enum.TryParse(eventType, out kind) && Enum.TryParse(targetType, out target) &&
            AnalyticsEvent.ValidTarget(kind, target);
    }
}
