namespace HawalekNow.Domain.Modules.Reports;

public static class ReportReasonRules
{
    public static bool Product(string? reason) => reason?.Trim() is "WrongPrice" or "WrongAvailability" or "MisleadingContent" or "ProhibitedProduct" or "Other";
    public static bool Valid(ReportTargetKind kind, string? reason) => kind == ReportTargetKind.Product && Product(reason);
    public static bool Note(string? note) => note is null || note.Length <= 2000 && !note.Contains('\0');
}
