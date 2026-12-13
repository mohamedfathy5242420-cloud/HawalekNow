namespace HawalekNow.Domain.Modules.Reports;

public static class ReportReasonRules
{
    public static bool Product(string? reason) => reason?.Trim() is "WrongPrice" or "WrongAvailability" or "MisleadingContent" or "ProhibitedProduct" or "Other";
    public static bool PickupPoint(string? reason) => reason?.Trim() is "WrongLocation" or "MissingLocation" or "UnsafeLocation" or "UnusedLocation" or "RequestAlternativeLocation" or "Other";
    public static bool Valid(ReportTargetKind kind, string? reason) => kind switch
    {
        ReportTargetKind.Product => Product(reason),
        ReportTargetKind.PickupPoint => PickupPoint(reason),
        _ => false
    };
    public static bool Review(string? reason) => !string.IsNullOrWhiteSpace(reason) && reason.Length <= 1000 && !reason.Contains('\0');
    public static bool Note(string? note) => note is null || note.Length <= 2000 && !note.Contains('\0');
}
