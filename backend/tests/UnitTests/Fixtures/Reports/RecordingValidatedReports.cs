using HawalekNow.Application.Modules.Notifications.Contracts;

namespace HawalekNow.UnitTests.Fixtures.Reports;

public sealed class RecordingValidatedReports : IValidatedReportNotifications
{
    public bool Fail { get; set; }
    public int Calls { get; private set; }
    public Guid ReportId { get; private set; }

    public Task AddInsideTransactionAsync(Guid reportId, Guid merchantUserId, Guid targetId, string targetKind, CancellationToken cancellationToken)
    {
        Calls++;
        if (Fail)
            throw new InvalidOperationException("test failure");
        ReportId = reportId;
        return Task.CompletedTask;
    }
}
