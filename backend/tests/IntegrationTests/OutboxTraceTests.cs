using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Hangfire;
using HawalekNow.Api.Shared.Diagnostics;
using HawalekNow.Application.Modules.Notifications.Abstractions;
using HawalekNow.Application.Shared.Diagnostics;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.Notifications;
using HawalekNow.IntegrationTests.Fixtures.Pipeline;
using HawalekNow.IntegrationTests.Fixtures.Tracing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;

namespace HawalekNow.IntegrationTests;

public sealed class OutboxTraceTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task HTTP_domain_event_outbox_and_real_Hangfire_SMTP_retry_share_a_redacted_correlation()
    {
        var staticLogger = Log.Logger;
        var sink = new EventSink();
        var attempts = new TraceAttempts();
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        await using var factory = new IdentityApiFactory(database, clock, services =>
        {
            services.AddSerilog(configuration => configuration.ConfigureSafePipelineLogging().WriteTo.Sink(sink), preserveStaticLogger: true);
            services.AddScoped<NotificationEmailTransport>();
            services.RemoveAll<INotificationEmailTransport>();
            services.AddScoped<INotificationEmailTransport>(provider => new FailOnceNotificationTransport(provider.GetRequiredService<NotificationEmailTransport>(), attempts));
        }, new Dictionary<string, string?>
        {
            ["Background:Enabled"] = "true",
            ["FileStorage:Root"] = StoreTestData.Root(),
            ["Email:SmtpPort"] = MailpitProbe.SmtpPort.ToString(System.Globalization.CultureInfo.InvariantCulture)
        });
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, scenario.Setup.Admin);
        const string trace = "p08-domain-worker-trace";
        using var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/admin/reports/{scenario.Report.Id}/review")
        {
            Content = JsonContent.Create(new { status = "Resolved", rowVersion = scenario.Version, reason = "private-admin-resolution-sentinel" })
        };
        await BrowserRequests.AddCsrfAsync(client, request);
        request.Headers.Add(CorrelationIdMiddleware.HeaderName, trace);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(trace, Assert.Single(response.Headers.GetValues(CorrelationIdMiddleware.HeaderName)));
        factory.Services.GetRequiredService<IBackgroundJobClient>().Enqueue<OutboxPump>(pump => pump.RunAsync(CancellationToken.None));
        var failed = await TraceTestData.WaitAsync(database, scenario.Report.Id,
            value => value.State == OutboxState.Pending && value.Attempts == 1 && value.LastFailureCode == "delivery.failed");
        Assert.Equal(trace, failed.CorrelationId);
        Assert.Equal(1, attempts.Calls);
        clock.Advance(TimeSpan.FromSeconds(11));
        factory.Services.GetRequiredService<IBackgroundJobClient>().Enqueue<OutboxPump>(pump => pump.RunAsync(CancellationToken.None));
        var sent = await TraceTestData.WaitAsync(database, scenario.Report.Id, value => value.State == OutboxState.Sent);
        await TraceTestData.WaitLogAsync(sink, scenario.Report.Id, "Completed");
        Assert.Equal(2, sent.Attempts);
        Assert.Equal(2, attempts.Calls);
        await using (var read = database.CreateContext())
            Assert.NotNull((await read.Set<ReportNotification>().SingleAsync(value => value.ReportId == scenario.Report.Id)).SmtpAcceptedAt);
        Assert.Single(await MailpitProbe.MessagesAsync(scenario.Setup.Owner.Email));
        var events = sink.Events.Where(entry => Equals(TraceTestData.Scalar(entry, "CorrelationId"), trace)).ToArray();
        Assert.Contains(events, entry => entry.MessageTemplate.Text == PipelineLog.Started && Equals(TraceTestData.Scalar(entry, "RequestType"), "ReviewReportCommand"));
        Assert.Contains(events, entry => entry.MessageTemplate.Text == PipelineLog.Measured);
        var finished = events.Where(entry => entry.MessageTemplate.Text == OutboxLog.Finished && Equals(TraceTestData.Scalar(entry, "MessageId"), scenario.Report.Id)).ToArray();
        Assert.Equal(new[] { "Retry", "Completed" }, finished.Select(entry => Assert.IsType<string>(TraceTestData.Scalar(entry, "Outcome"))));
        Assert.Equal(new[] { 1, 2 }, finished.Select(entry => Assert.IsType<int>(TraceTestData.Scalar(entry, "Attempt"))));
        TraceTestData.Redacted(sink, scenario.Customer.Email, scenario.Setup.Owner.Email, scenario.Setup.Admin.Email,
            scenario.Setup.Admin.Password, "private-report-note", "private-admin-resolution-sentinel", "private-mail-transport-exception-sentinel",
            failed.ProtectedPayload, "ProtectedPayload", "SubjectId", "Authorization", "ImageKey", "ReviewReason");
        var formatter = new Serilog.Formatting.Json.JsonFormatter(renderMessage: true);
        foreach (var entry in finished)
        {
            using var writer = new StringWriter();
            formatter.Format(entry, writer);
            using var json = JsonDocument.Parse(writer.ToString());
            Assert.Equal(trace, json.RootElement.GetProperty("Properties").GetProperty("CorrelationId").GetString());
            Assert.Equal(scenario.Report.Id, json.RootElement.GetProperty("Properties").GetProperty("MessageId").GetGuid());
        }
        Assert.Same(staticLogger, Log.Logger);
    }

    [Fact]
    public async Task Legacy_null_correlation_and_poison_payload_use_a_safe_fallback_and_restore_the_scope()
    {
        var sink = new EventSink();
        await using var factory = new IdentityApiFactory(database, configure: services =>
            services.AddSerilog(configuration => configuration.ConfigureSafePipelineLogging().WriteTo.Sink(sink), preserveStaticLogger: true));
        var message = new OutboxMessage
        {
            Kind = EmailOtpHandler.MessageKind,
            ProtectedPayload = "private-invalid-payload-sentinel",
            CreatedAt = DateTimeOffset.UtcNow,
            NextAttemptAt = DateTimeOffset.UtcNow
        };
        await using (var write = database.CreateContext())
        {
            write.Add(message);
            await write.SaveChangesAsync();
        }
        await using var scope = factory.Services.CreateAsyncScope();
        var correlation = scope.ServiceProvider.GetRequiredService<CorrelationContext>();
        correlation.Initialize("before-pump");
        await scope.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(default);
        Assert.Equal("before-pump", correlation.Id);
        await using (var read = database.CreateContext())
        {
            var saved = await read.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id);
            Assert.Equal(OutboxState.Failed, saved.State);
            Assert.Equal("message.invalid", saved.LastFailureCode);
            Assert.Null(saved.CorrelationId);
        }
        var finished = Assert.Single(sink.Events, entry => entry.MessageTemplate.Text == OutboxLog.Finished);
        Assert.Equal("DeadLetter", TraceTestData.Scalar(finished, "Outcome"));
        Assert.Equal("message.invalid", TraceTestData.Scalar(finished, "FailureCode"));
        var trace = Assert.IsType<string>(TraceTestData.Scalar(finished, "CorrelationId"));
        Assert.True(CorrelationContext.IsValid(trace));
        Assert.NotEqual("before-pump", trace);
        TraceTestData.Redacted(sink, message.ProtectedPayload, "private-invalid", "CryptographicException");
        // The existing change interceptor also propagates the trusted scope when it creates a search intention.
        correlation.Initialize("interceptor-trace");
        var context = scope.ServiceProvider.GetRequiredService<HawalekDbContext>();
        await using var transaction = await context.BeginAsync();
        context.Add(Activity.Create("نشاط تتبع", "Tracing activity", true));
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        await using var verify = database.CreateContext();
        Assert.Equal("interceptor-trace", (await verify.Set<OutboxMessage>().SingleAsync(value => value.Kind == "Search.Refresh.v1")).CorrelationId);
    }

    [Fact]
    public async Task Cancellation_is_propagated_unchanged_with_a_Canceled_event_and_recoverable_lease()
    {
        var sink = new EventSink();
        using var root = new LoggerConfiguration().ConfigureSafePipelineLogging().WriteTo.Sink(sink).CreateLogger();
        using var loggerFactory = new Serilog.Extensions.Logging.SerilogLoggerFactory(root, dispose: false);
        using var cancellation = new CancellationTokenSource();
        var handler = new CanceledOutboxHandler(cancellation);
        await using var context = database.CreateContext();
        var message = new OutboxMessage { Kind = handler.Kind, ProtectedPayload = "private-cancellation-payload", CorrelationId = "cancel-trace", CreatedAt = DateTimeOffset.UtcNow, NextAttemptAt = DateTimeOffset.UtcNow };
        context.Add(message);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var correlation = new CorrelationContext();
        correlation.Initialize("before-cancel");
        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new OutboxPump(context, [handler], TimeProvider.System,
            loggerFactory.CreateLogger<OutboxPump>(), correlation).RunAsync(cancellation.Token));
        Assert.Same(handler.Error, error);
        Assert.Equal("before-cancel", correlation.Id);
        var saved = await context.Set<OutboxMessage>().SingleAsync();
        Assert.Equal(OutboxState.Processing, saved.State);
        Assert.NotNull(saved.LeaseId);
        Assert.Equal("Canceled", TraceTestData.Scalar(Assert.Single(sink.Events, entry => entry.MessageTemplate.Text == OutboxLog.Finished), "Outcome"));
        TraceTestData.Redacted(sink, "private-cancellation");
    }

    [Fact]
    public async Task A_lost_lease_is_logged_as_LeaseLost_without_claiming_success_or_overwriting_the_new_owner()
    {
        var sink = new EventSink();
        using var root = new LoggerConfiguration().ConfigureSafePipelineLogging().WriteTo.Sink(sink).CreateLogger();
        using var loggerFactory = new Serilog.Extensions.Logging.SerilogLoggerFactory(root, dispose: false);
        var handler = new LeaseStealingOutboxHandler(database);
        await using var context = database.CreateContext();
        var message = new OutboxMessage { Kind = handler.Kind, ProtectedPayload = "private-lease-payload", CorrelationId = "lease-trace", CreatedAt = DateTimeOffset.UtcNow, NextAttemptAt = DateTimeOffset.UtcNow };
        context.Add(message);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        await new OutboxPump(context, [handler], TimeProvider.System, loggerFactory.CreateLogger<OutboxPump>()).RunAsync(default);
        var saved = await context.Set<OutboxMessage>().SingleAsync();
        Assert.Equal(OutboxState.Processing, saved.State);
        Assert.Equal(handler.NewLease, saved.LeaseId);
        var finished = Assert.Single(sink.Events, entry => entry.MessageTemplate.Text == OutboxLog.Finished);
        Assert.Equal("LeaseLost", TraceTestData.Scalar(finished, "Outcome"));
        TraceTestData.Redacted(sink, message.ProtectedPayload);
    }
}
