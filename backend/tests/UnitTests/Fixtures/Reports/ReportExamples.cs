using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.UnitTests.Fixtures.Reports;

public static class ReportExamples
{
    public static Report At(ReportStatus status)
    {
        var report = Report.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Other", null, null, DateTimeOffset.UtcNow);
        if (status is ReportStatus.UnderReview or ReportStatus.Resolved)
            report.TryReview(ReportStatus.UnderReview, Guid.NewGuid(), "Manual review", DateTimeOffset.UtcNow);
        if (status is ReportStatus.Resolved or ReportStatus.Dismissed)
            report.TryReview(status, Guid.NewGuid(), "Manual decision", DateTimeOffset.UtcNow);
        return report;
    }
}
