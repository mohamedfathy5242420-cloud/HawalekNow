namespace HawalekNow.Application.Modules.Reports.Models;

public sealed record ReportReceipt(Guid Id, string Kind, Guid TargetId, string Status, DateTimeOffset CreatedAt, bool HasAttachment);
