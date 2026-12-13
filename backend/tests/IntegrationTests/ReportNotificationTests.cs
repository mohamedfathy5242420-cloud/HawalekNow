using Hangfire;
using HawalekNow.Application.Modules.Notifications.Contracts;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Storage;
using HawalekNow.IntegrationTests.Fixtures.Notifications;
using HawalekNow.IntegrationTests.Fixtures.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

// Each test owns a database: restarted pumps never consume another fixture's intentions.
public sealed class ReportNotificationTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    private readonly ManualTimeProvider clock = new(DateTimeOffset.UtcNow);
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task Decision_audit_and_one_private_intention_commit_together_and_replays_send_once()
    {
        var transport = new CaptureNotificationTransport();
        await using var factory = NotificationTestData.Factory(database, clock, transport);
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        await using (var read = database.CreateContext())
            Assert.False(await read.Set<ReportNotification>().AnyAsync());
        await NotificationTestData.ResolveAsync(factory, scenario);
        OutboxMessage message;
        await using (var read = database.CreateContext())
        {
            var ledger = await read.Set<ReportNotification>().SingleAsync();
            message = await read.Set<OutboxMessage>().AsNoTracking().SingleAsync(value => value.Kind == ValidatedReportHandler.MessageKind);
            Assert.Equal(scenario.Report.Id, ledger.ReportId);
            Assert.Equal(message.Id, ledger.MessageId);
            Assert.Equal(2, await read.Set<AuditEntry>().CountAsync(value => value.TargetKind == "Report" && value.TargetId == scenario.Report.Id));
            Assert.Equal(ReportStatus.Resolved, (await read.Set<Report>().SingleAsync(value => value.Id == scenario.Report.Id)).Status);
            Assert.Null(ledger.SmtpAcceptedAt);
            Assert.Empty(transport.Accepted);
        }
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<HawalekNow.Infrastructure.Shared.Persistence.HawalekDbContext>();
            var intents = scope.ServiceProvider.GetRequiredService<IValidatedReportNotifications>();
            await Assert.ThrowsAsync<InvalidOperationException>(() => intents.AddInsideTransactionAsync(scenario.Report.Id, scenario.Setup.Owner.Id, scenario.Setup.Product.Id, "Product", default));
            await using var transaction = await context.BeginAsync();
            await intents.AddInsideTransactionAsync(scenario.Report.Id, scenario.Setup.Owner.Id, scenario.Setup.Product.Id, "Product", default);
            await intents.AddInsideTransactionAsync(scenario.Report.Id, scenario.Setup.Owner.Id, scenario.Setup.Product.Id, "Product", default);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        await NotificationTestData.PumpAsync(factory);
        var email = Assert.Single(transport.Accepted);
        Assert.Equal(scenario.Setup.Owner.Email, email.Recipient);
        Assert.Equal(message.Id, email.MessageId);
        Assert.Contains(scenario.Report.Id.ToString("N"), email.Text);
        foreach (var value in new[] { scenario.Customer.Email, scenario.Customer.Id.ToString("N"), "private-report-note", "private-admin-resolution-reason", "private-admin-start-reason" })
            Assert.DoesNotContain(value, email.Text + email.Subject);
        await using (var read = database.CreateContext())
        {
            var report = await read.Set<Report>().SingleAsync(value => value.Id == scenario.Report.Id);
            Assert.DoesNotContain(report.ImageKey!, email.Text);
            Assert.NotNull((await read.Set<ReportNotification>().SingleAsync()).SmtpAcceptedAt);
            Assert.Equal(OutboxState.Sent, (await read.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id)).State);
        }
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var handler = scope.ServiceProvider.GetServices<IOutboxHandler>().Single(value => value.Kind == ValidatedReportHandler.MessageKind);
            Assert.Equal(OutboxHandlingResult.Completed, await handler.HandleAsync(message.Id, message.ProtectedPayload, default));
        }
        await NotificationTestData.PumpAsync(factory);
        Assert.Single(transport.Accepted);
    }

    [Fact]
    public async Task Failed_decision_rolls_back_report_audit_outbox_and_notification_ledger()
    {
        await using var factory = NotificationTestData.Factory(database, clock, new CaptureNotificationTransport());
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        await using (var context = ReportTestData.Context(database, new RejectReportSave()))
        {
            var service = ReportReviewTestData.Service(database, context, new LocalFileStorage(StoreTestData.Root(), clock), clock);
            Assert.Equal(ErrorKind.Conflict, (await service.ReviewAsync(scenario.Setup.Admin.Id, scenario.Report.Id,
                "Resolved", scenario.Version, "private-admin-resolution-reason", default)).Error!.Kind);
        }
        await using var read = database.CreateContext();
        Assert.Equal(ReportStatus.UnderReview, (await read.Set<Report>().SingleAsync(value => value.Id == scenario.Report.Id)).Status);
        Assert.Equal(1, await read.Set<AuditEntry>().CountAsync(value => value.TargetKind == "Report" && value.TargetId == scenario.Report.Id));
        Assert.False(await read.Set<ReportNotification>().AnyAsync());
        Assert.False(await read.Set<OutboxMessage>().AnyAsync(value => value.Kind == ValidatedReportHandler.MessageKind));
        await using var scope = factory.Services.CreateAsyncScope();
        Assert.True((await scope.ServiceProvider.GetRequiredService<IReportReviewService>().ReviewAsync(scenario.Setup.Admin.Id,
            scenario.Report.Id, "Dismissed", scenario.Version, "manual dismissal", default)).IsSuccess);
        Assert.False(await read.Set<ReportNotification>().AnyAsync());
        Assert.False(await read.Set<OutboxMessage>().AnyAsync(value => value.Kind == ValidatedReportHandler.MessageKind));
    }

    [Fact]
    public async Task Failure_before_acceptance_retries_after_process_restart_with_persisted_intention()
    {
        var transport = new CaptureNotificationTransport(1);
        string recipient;
        await using (var factory = NotificationTestData.Factory(database, clock, transport))
        {
            var scenario = await NotificationTestData.ReadyAsync(database, factory, pickup: true);
            recipient = scenario.Setup.Owner.Email;
            await NotificationTestData.ResolveAsync(factory, scenario);
            await NotificationTestData.PumpAsync(factory);
        }
        await using (var read = database.CreateContext())
        {
            var message = await read.Set<OutboxMessage>().SingleAsync(value => value.Kind == ValidatedReportHandler.MessageKind);
            Assert.Equal(OutboxState.Pending, message.State);
            Assert.Equal("delivery.failed", message.LastFailureCode);
            Assert.Equal(1, message.Attempts);
            Assert.Null((await read.Set<ReportNotification>().SingleAsync()).SmtpAcceptedAt);
        }
        Assert.Empty(transport.Accepted);
        clock.Advance(TimeSpan.FromSeconds(11));
        await using var restarted = NotificationTestData.Factory(database, clock, transport);
        await NotificationTestData.PumpAsync(restarted);
        Assert.Equal(recipient, Assert.Single(transport.Accepted).Recipient);
        Assert.Equal(2, transport.Attempts);
    }

    [Fact]
    public async Task Expired_worker_lease_is_recovered_and_a_deleted_recipient_is_suppressed()
    {
        var transport = new CaptureNotificationTransport();
        await using var factory = NotificationTestData.Factory(database, clock, transport);
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        await NotificationTestData.ResolveAsync(factory, scenario);
        await using (var read = database.CreateContext())
            await read.Set<OutboxMessage>().Where(value => value.Kind != ValidatedReportHandler.MessageKind).ExecuteUpdateAsync(setters => setters.SetProperty(value => value.State, OutboxState.Sent));
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var claimed = await scope.ServiceProvider.GetRequiredService<OutboxPump>().ClaimAsync(default);
            Assert.NotNull(claimed);
            Assert.Equal(ValidatedReportHandler.MessageKind, claimed.Kind);
        }
        clock.Advance(TimeSpan.FromMinutes(3));
        await NotificationTestData.PumpAsync(factory);
        Assert.Single(transport.Accepted);
        var second = await NotificationTestData.ReadyAsync(database, factory, pickup: true);
        await NotificationTestData.ResolveAsync(factory, second);
        await using (var read = database.CreateContext())
            await read.Set<ApplicationUser>().Where(value => value.Id == second.Setup.Owner.Id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(value => value.AccessStatus, AccountAccessStatus.Deleted));
        await NotificationTestData.PumpAsync(factory);
        Assert.Single(transport.Accepted);
        await using var verify = database.CreateContext();
        Assert.NotNull((await verify.Set<ReportNotification>().SingleAsync(value => value.ReportId == second.Report.Id)).SuppressedAt);
    }

    [Fact]
    public async Task SMTP_acceptance_followed_by_SQL_rollback_can_duplicate_delivery_and_is_not_exactly_once()
    {
        var transport = new CaptureNotificationTransport();
        await using var factory = NotificationTestData.Factory(database, clock, transport);
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        await NotificationTestData.ResolveAsync(factory, scenario);
        OutboxMessage message;
        await using (var read = database.CreateContext())
            message = await read.Set<OutboxMessage>().AsNoTracking().SingleAsync(value => value.Kind == ValidatedReportHandler.MessageKind);
        await using (var context = ReportTestData.Context(database, new RejectNotificationAcceptance()))
            await Assert.ThrowsAsync<DbUpdateException>(() => NotificationTestData.Handler(database, context, transport, clock)
                .HandleAsync(message.Id, message.ProtectedPayload, default));
        Assert.Single(transport.Accepted);
        await using (var read = database.CreateContext())
            Assert.Null((await read.Set<ReportNotification>().SingleAsync()).SmtpAcceptedAt);
        await NotificationTestData.PumpAsync(factory);
        Assert.Equal(2, transport.Accepted.Count);
        Assert.All(transport.Accepted, value => Assert.Equal(message.Id, value.MessageId));
    }

    [Fact]
    public async Task Lost_real_SMTP_ack_is_retried_and_Mailpit_observes_the_duplicated_acceptance()
    {
        await using var proxy = new AckLossSmtpProxy();
        await using var factory = NotificationTestData.Factory(database, clock, smtpPort: proxy.Port);
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        await NotificationTestData.ResolveAsync(factory, scenario);
        await NotificationTestData.PumpAsync(factory);
        Assert.Single(await MailpitProbe.MessagesAsync(scenario.Setup.Owner.Email));
        await using (var read = database.CreateContext())
        {
            Assert.Equal(OutboxState.Pending, (await read.Set<OutboxMessage>().SingleAsync(value => value.Kind == ValidatedReportHandler.MessageKind)).State);
            Assert.Null((await read.Set<ReportNotification>().SingleAsync()).SmtpAcceptedAt);
        }
        clock.Advance(TimeSpan.FromSeconds(11));
        await NotificationTestData.PumpAsync(factory);
        var messages = await MailpitProbe.MessagesAsync(scenario.Setup.Owner.Email);
        Assert.Equal(2, messages.Length);
        Assert.Equal(messages[0], messages[1]);
        Assert.All(messages, text =>
        {
            Assert.DoesNotContain(scenario.Customer.Email, text);
            Assert.DoesNotContain("private-report-note", text);
            Assert.DoesNotContain("private-admin-resolution-reason", text);
        });
    }

    [Fact]
    public async Task Real_Hangfire_worker_delivers_committed_intention_over_the_existing_SMTP_channel()
    {
        await using var factory = NotificationTestData.Factory(database, background: true);
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        await NotificationTestData.ResolveAsync(factory, scenario);
        factory.Services.GetRequiredService<IBackgroundJobClient>().Enqueue<OutboxPump>(pump => pump.RunAsync(CancellationToken.None));
        var accepted = false;
        var deadline = DateTimeOffset.UtcNow.AddSeconds(30);
        while (DateTimeOffset.UtcNow < deadline)
        {
            await using var read = database.CreateContext();
            accepted = await read.Set<ReportNotification>().AnyAsync(value => value.ReportId == scenario.Report.Id && value.SmtpAcceptedAt != null);
            if (accepted)
                break;
            await Task.Delay(100);
        }
        Assert.True(accepted, "Owned Hangfire worker did not persist SMTP acceptance.");
        Assert.Single(await MailpitProbe.MessagesAsync(scenario.Setup.Owner.Email));
    }
}
