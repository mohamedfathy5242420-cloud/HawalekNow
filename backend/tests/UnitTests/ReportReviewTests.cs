using HawalekNow.Domain.Modules.Reports;
using HawalekNow.UnitTests.Fixtures.Reports;

namespace HawalekNow.UnitTests;

public sealed class ReportReviewTests
{
    [Theory]
    [InlineData(ReportStatus.Open, ReportStatus.Open, false)]
    [InlineData(ReportStatus.Open, ReportStatus.UnderReview, true)]
    [InlineData(ReportStatus.Open, ReportStatus.Resolved, false)]
    [InlineData(ReportStatus.Open, ReportStatus.Dismissed, true)]
    [InlineData(ReportStatus.UnderReview, ReportStatus.Open, false)]
    [InlineData(ReportStatus.UnderReview, ReportStatus.UnderReview, false)]
    [InlineData(ReportStatus.UnderReview, ReportStatus.Resolved, true)]
    [InlineData(ReportStatus.UnderReview, ReportStatus.Dismissed, true)]
    [InlineData(ReportStatus.Resolved, ReportStatus.Open, false)]
    [InlineData(ReportStatus.Resolved, ReportStatus.UnderReview, false)]
    [InlineData(ReportStatus.Resolved, ReportStatus.Resolved, false)]
    [InlineData(ReportStatus.Resolved, ReportStatus.Dismissed, false)]
    [InlineData(ReportStatus.Dismissed, ReportStatus.Open, false)]
    [InlineData(ReportStatus.Dismissed, ReportStatus.UnderReview, false)]
    [InlineData(ReportStatus.Dismissed, ReportStatus.Resolved, false)]
    [InlineData(ReportStatus.Dismissed, ReportStatus.Dismissed, false)]
    public void Review_transition_matrix_is_explicit_and_terminal(ReportStatus from, ReportStatus to, bool allowed)
    {
        var report = ReportExamples.At(from);
        var actor = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var previous = (report.Status, report.ReviewedBy, report.ReviewReason, report.ReviewedAt);
        Assert.Equal(allowed, report.TryReview(to, actor, "decision", now));
        if (allowed)
        {
            Assert.Equal(to, report.Status);
            Assert.Equal(actor, report.ReviewedBy);
            Assert.Equal("decision", report.ReviewReason);
            Assert.Equal(now, report.ReviewedAt);
        }
        else
            Assert.Equal(previous, (report.Status, report.ReviewedBy, report.ReviewReason, report.ReviewedAt));
    }

    [Fact]
    public void Actor_reason_and_time_are_required_before_any_state_change()
    {
        var report = ReportExamples.At(ReportStatus.Open);
        Assert.False(report.TryReview(ReportStatus.UnderReview, Guid.Empty, "reason", DateTimeOffset.UtcNow));
        Assert.False(report.TryReview(ReportStatus.UnderReview, Guid.NewGuid(), " ", DateTimeOffset.UtcNow));
        Assert.False(report.TryReview(ReportStatus.UnderReview, Guid.NewGuid(), new string('x', 1001), DateTimeOffset.UtcNow));
        Assert.False(report.TryReview(ReportStatus.UnderReview, Guid.NewGuid(), "reason", default));
        Assert.Null(report.ReviewedBy);
        Assert.Equal(ReportStatus.Open, report.Status);
    }
}
