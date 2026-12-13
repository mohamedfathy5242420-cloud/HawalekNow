using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Validation;

public static class ReportReviewInput
{
    public static bool State(string? value) => value is "UnderReview" or "Resolved" or "Dismissed";
    public static bool Version(string? value)
    {
        if (value is null)
            return false;
        try { return Convert.FromBase64String(value).Length == 8; }
        catch (FormatException) { return false; }
    }
}
