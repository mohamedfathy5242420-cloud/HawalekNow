namespace HawalekNow.Domain.Modules.Analytics;

public sealed class AnalyticsEvent
{
    public Guid Id { get; private set; }
    // An actor-scoped receipt; the client's original EventId is never persisted.
    public Guid RequestId { get; private set; }
    public string ActorKey { get; private set; } = "";
    public bool Anonymous { get; private set; }
    public AnalyticsEventKind Kind { get; private set; }
    public AnalyticsTargetKind TargetKind { get; private set; }
    public Guid TargetId { get; private set; }
    public Guid StoreId { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public bool Counted { get; private set; }
    private AnalyticsEvent() { }

    public static AnalyticsEvent Capture(Guid requestId, string actorKey, bool anonymous, AnalyticsEventKind kind,
        AnalyticsTargetKind targetKind, Guid targetId, Guid storeId, DateTimeOffset occurredAt, bool counted = true)
    {
        if (requestId == Guid.Empty || targetId == Guid.Empty || storeId == Guid.Empty || occurredAt == default ||
            actorKey is not { Length: 64 } || actorKey.Any(value => !char.IsAsciiHexDigit(value)) || !ValidTarget(kind, targetKind) ||
            targetKind == AnalyticsTargetKind.Store && targetId != storeId)
            throw new ArgumentException("Valid limited analytics facts are required.");
        return new()
        {
            Id = Guid.CreateVersion7(),
            RequestId = requestId,
            ActorKey = actorKey,
            Anonymous = anonymous,
            Kind = kind,
            TargetKind = targetKind,
            TargetId = targetId,
            StoreId = storeId,
            OccurredAt = occurredAt.ToUniversalTime(),
            Counted = counted
        };
    }

    public static bool ValidTarget(AnalyticsEventKind kind, AnalyticsTargetKind target) => kind switch
    {
        AnalyticsEventKind.SearchImpression or AnalyticsEventKind.ProductView or AnalyticsEventKind.ProductSave => target == AnalyticsTargetKind.Product,
        AnalyticsEventKind.StoreView or AnalyticsEventKind.StoreSave => target == AnalyticsTargetKind.Store,
        AnalyticsEventKind.Phone or AnalyticsEventKind.WhatsApp => target is AnalyticsTargetKind.Product or AnalyticsTargetKind.Store,
        _ => false
    };
}
