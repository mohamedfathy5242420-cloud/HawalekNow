namespace HawalekNow.Domain.Modules.Reports;

public sealed record ReportValidated(Guid ReportId, Guid MerchantUserId, Guid TargetId, string TargetKind);
