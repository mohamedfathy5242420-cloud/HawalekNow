namespace HawalekNow.Domain.Modules.Notifications;

public sealed class ReportNotification
{
    public Guid ReportId { get; private set; }
    public Guid MerchantUserId { get; private set; }
    public Guid TargetId { get; private set; }
    public string TargetKind { get; private set; } = "";
    public Guid MessageId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? SmtpAcceptedAt { get; private set; }
    public DateTimeOffset? SuppressedAt { get; private set; }
    private ReportNotification() { }
    public static ReportNotification Create(Guid reportId, Guid merchantUserId, Guid targetId, string targetKind,
        Guid messageId, DateTimeOffset now)
    {
        if (reportId == Guid.Empty || merchantUserId == Guid.Empty || targetId == Guid.Empty || messageId == Guid.Empty ||
            targetKind is not ("Product" or "PickupPoint") || now == default)
            throw new ArgumentException("Valid report notification identities are required.");
        return new()
        {
            ReportId = reportId,
            MerchantUserId = merchantUserId,
            TargetId = targetId,
            TargetKind = targetKind,
            MessageId = messageId,
            CreatedAt = now.ToUniversalTime()
        };
    }
    public bool TryAccept(DateTimeOffset now)
    {
        if (now == default || SmtpAcceptedAt is not null || SuppressedAt is not null)
            return false;
        SmtpAcceptedAt = now.ToUniversalTime();
        return true;
    }
    public bool TrySuppress(DateTimeOffset now)
    {
        if (now == default || SmtpAcceptedAt is not null || SuppressedAt is not null)
            return false;
        SuppressedAt = now.ToUniversalTime();
        return true;
    }
}
