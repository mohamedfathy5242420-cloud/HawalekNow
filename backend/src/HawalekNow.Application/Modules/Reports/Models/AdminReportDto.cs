namespace HawalekNow.Application.Modules.Reports.Models;

public sealed record AdminReportDto(Guid Id, string Kind, Guid TargetId, Guid StoreId, string Reason,
    string? Note, string Status, DateTimeOffset CreatedAt, bool HasAttachment, string RowVersion);
