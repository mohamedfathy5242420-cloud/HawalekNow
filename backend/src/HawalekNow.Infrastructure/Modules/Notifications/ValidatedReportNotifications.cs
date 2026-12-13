using HawalekNow.Application.Modules.Notifications.Contracts;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Notifications;

public sealed class ValidatedReportNotifications(HawalekDbContext context, OutboxWriter writer,
    PayloadProtection protection, ReportNotificationLock notificationLock, TimeProvider clock) : IValidatedReportNotifications
{
    public async Task AddInsideTransactionAsync(Guid reportId, Guid merchantUserId, Guid targetId, string targetKind, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("A valid-report intention requires the review's SQL transaction.");
        if (merchantUserId == Guid.Empty || targetId == Guid.Empty || targetKind is not ("Product" or "PickupPoint"))
            throw new ArgumentException("A merchant and valid report target are required.");
        await notificationLock.AcquireAsync(reportId, cancellationToken);
        var existing = context.Set<ReportNotification>().Local.SingleOrDefault(value => value.ReportId == reportId)
            ?? await context.Set<ReportNotification>().AsNoTracking().SingleOrDefaultAsync(value => value.ReportId == reportId, cancellationToken);
        if (existing is not null)
        {
            if (existing.MerchantUserId != merchantUserId || existing.TargetId != targetId || existing.TargetKind != targetKind)
                throw new InvalidOperationException("The report notification identity cannot change.");
            return;
        }
        var messageId = writer.Add(ValidatedReportHandler.MessageKind,
            protection.Protect(ValidatedReportHandler.MessageKind, new ValidatedReportPayload(reportId)), merchantUserId, reportId);
        context.Add(ReportNotification.Create(reportId, merchantUserId, targetId, targetKind, messageId, clock.GetUtcNow()));
    }
}
