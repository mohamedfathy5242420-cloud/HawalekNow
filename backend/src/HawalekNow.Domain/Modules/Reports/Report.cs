namespace HawalekNow.Domain.Modules.Reports;

public sealed class Report
{
    public Guid Id { get; private set; }
    public Guid ReporterId { get; private set; }
    public ReportTargetKind Kind { get; private set; }
    public Guid TargetId { get; private set; }
    public Guid StoreId { get; private set; }
    public Guid MerchantUserId { get; private set; }
    public string Reason { get; private set; } = "";
    public string? Note { get; private set; }
    public string? ImageKey { get; private set; }
    public ReportStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    private Report() { }

    public static Report Create(Guid reporterId, Guid targetId, Guid storeId, Guid merchantUserId,
        string reason, string? note, string? imageKey, DateTimeOffset now, ReportTargetKind kind = ReportTargetKind.Product)
    {
        if (reporterId == Guid.Empty || targetId == Guid.Empty || storeId == Guid.Empty || merchantUserId == Guid.Empty ||
            now == default || !ReportReasonRules.Valid(kind, reason) || !ReportReasonRules.Note(note) ||
            imageKey is not null && (imageKey.Length != 32 || imageKey.Any(value => value is not (>= '0' and <= '9' or >= 'a' and <= 'f'))))
            throw new ArgumentException("Valid report identities, reason, note and generated image key are required.");
        return new()
        {
            Id = Guid.CreateVersion7(),
            ReporterId = reporterId,
            Kind = kind,
            TargetId = targetId,
            StoreId = storeId,
            MerchantUserId = merchantUserId,
            Reason = reason.Trim(),
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            ImageKey = imageKey,
            Status = ReportStatus.Open,
            CreatedAt = now.ToUniversalTime()
        };
    }
}
