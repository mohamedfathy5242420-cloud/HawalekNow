using HawalekNow.Application.Modules.Notifications.Contracts;
using HawalekNow.Application.Modules.Reports.Features.Review.ReportValidated;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.UnitTests.Fixtures.Reports;

namespace HawalekNow.UnitTests;

public sealed class ReportDomainEventTests
{
    [Fact]
    public void Only_a_successful_resolution_emits_limited_data()
    {
        var report = Report.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "WrongPrice", "private", null, DateTimeOffset.UtcNow);
        var actor = Guid.NewGuid();
        Assert.False(report.TryReview(ReportStatus.Resolved, actor, "reason", DateTimeOffset.UtcNow));
        Assert.Null(report.ValidatedEvent);
        Assert.True(report.TryReview(ReportStatus.UnderReview, actor, "reason", DateTimeOffset.UtcNow));
        Assert.Null(report.ValidatedEvent);
        Assert.True(report.TryReview(ReportStatus.Resolved, actor, "reason", DateTimeOffset.UtcNow));
        Assert.Equal(new ReportValidated(report.Id, report.MerchantUserId, report.TargetId, "Product"), report.ValidatedEvent);
        Assert.False(report.TryReview(ReportStatus.Resolved, actor, "again", DateTimeOffset.UtcNow));
        report.AcceptEvents();
        Assert.Null(report.ValidatedEvent);
    }

    [Fact]
    public async Task Handler_propagates_failure_and_can_retry_without_external_services()
    {
        var sink = new RecordingValidatedReports { Fail = true };
        var handler = new ReportValidatedHandler(sink);
        var value = new ReportValidated(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Product");
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(value, default));
        sink.Fail = false;
        await handler.HandleAsync(value, default);
        Assert.Equal(value.ReportId, sink.ReportId);
        Assert.Equal(2, sink.Calls);
    }
}
