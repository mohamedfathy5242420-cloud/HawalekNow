using HawalekNow.Application.Modules.Notifications.Contracts;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.ReportValidated;

// Runs before the owning review transaction saves; never sends email here.
public sealed class ReportValidatedHandler(IValidatedReportNotifications notifications)
{
    public Task HandleAsync(Domain.Modules.Reports.ReportValidated value, CancellationToken cancellationToken) =>
        notifications.AddInsideTransactionAsync(value.ReportId, value.MerchantUserId, value.TargetId, value.TargetKind, cancellationToken);
}
