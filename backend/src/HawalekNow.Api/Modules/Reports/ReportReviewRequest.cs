namespace HawalekNow.Api.Modules.Reports;

public sealed record ReportReviewRequest(string Status, string RowVersion, string Reason);
