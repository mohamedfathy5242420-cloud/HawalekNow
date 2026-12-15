using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Notifications.Abstractions;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Notifications;

public sealed class ValidatedReportHandler(HawalekDbContext context, PayloadProtection protection,
    IAccountAccess accounts, INotificationEmailTransport transport, ReportNotificationLock notificationLock, TimeProvider clock) : IOutboxHandler
{
    public const string MessageKind = "notifications.report-validated.v1";
    public string Kind => MessageKind;
    public async Task<bool> CanRetryAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<ValidatedReportPayload>(Kind, protectedPayload);
        var notification = await context.Set<ReportNotification>().AsNoTracking()
            .SingleOrDefaultAsync(value => value.ReportId == payload.ReportId && value.MessageId == messageId, cancellationToken);
        var merchant = notification is null ? null : await accounts.FindAsync(notification.MerchantUserId, cancellationToken);
        return notification is { SuppressedAt: null, SmtpAcceptedAt: null } &&
            merchant is { AccountType: "Merchant", EmailConfirmed: true, IsActive: true } && !string.IsNullOrWhiteSpace(merchant.Email);
    }
    public async Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<ValidatedReportPayload>(Kind, protectedPayload);
        await using var transaction = await context.BeginAsync(cancellationToken);
        await notificationLock.AcquireAsync(payload.ReportId, cancellationToken);
        var notification = await context.Set<ReportNotification>().SingleOrDefaultAsync(value => value.ReportId == payload.ReportId, cancellationToken);
        if (notification is null || notification.MessageId != messageId)
            return OutboxHandlingResult.Suppressed;
        await context.Entry(notification).ReloadAsync(cancellationToken);
        if (notification.SuppressedAt is not null)
            return OutboxHandlingResult.Suppressed;
        // A restart/replay after our acceptance marker committed must not send again.
        if (notification.SmtpAcceptedAt is not null)
            return OutboxHandlingResult.Completed;
        var merchant = await accounts.FindForMutationAsync(notification.MerchantUserId, cancellationToken);
        if (merchant is not { AccountType: "Merchant", EmailConfirmed: true, IsActive: true } || string.IsNullOrWhiteSpace(merchant.Email))
        {
            notification.TrySuppress(clock.GetUtcNow());
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return OutboxHandlingResult.Suppressed;
        }
        await transport.SendAsync(new(merchant.Email, "HawalekNow report review",
            $"A report about your {notification.TargetKind} {notification.TargetId:N} was confirmed by manual review.\nReference: {notification.ReportId:N}.\n",
            notification.MessageId), cancellationToken);
        // SMTP and SQL cannot share an atomic commit. Lost SMTP ACK / SQL rollback may cause a duplicate email.
        notification.TryAccept(clock.GetUtcNow());
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return OutboxHandlingResult.Completed;
    }
}
