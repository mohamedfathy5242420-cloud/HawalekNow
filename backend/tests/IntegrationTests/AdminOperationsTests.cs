using System.Net;
using System.Net.Http.Json;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.IntegrationTests.Fixtures.Notifications;
using HawalekNow.IntegrationTests.Fixtures.Operations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class AdminOperationsTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task Counters_and_outbox_metadata_are_accurate_and_redacted_and_GET_does_not_initialize_Hangfire()
    {
        await using var factory = AdminOperationsTestData.Factory(database);
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        var unconfirmed = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer, false);
        var deleted = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var message = await AdminOperationsTestData.FailedAsync(database, "unsupported-private-email@example.invalid", "private-protected-payload");
        await using (var write = database.CreateContext())
        {
            (await write.Set<ApplicationUser>().SingleAsync(value => value.Id == deleted.Id)).MarkDeleted();
            var row = await write.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id);
            row.LastFailureCode = "private-exception-with-otp";
            row.SubjectId = scenario.Customer.Id;
            await write.SaveChangesAsync();
        }
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, scenario.Setup.Admin);
        await using (var before = database.CreateContext())
            Assert.Equal(0, await before.Database.SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'hangfire.Job', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]").SingleAsync());
        using var response = await client.GetAsync("/api/v1/admin/operations");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
        var summary = (await response.Content.ReadFromJsonAsync<AdminOperationsDto>())!;
        Assert.Equal(5, summary.Accounts.Sum(value => value.Count));
        Assert.Equal(1, summary.Accounts.Single(value => value.AccountType == "Customer" && value.AccessStatus == "Deleted").Count);
        Assert.Equal(1, summary.Accounts.Single(value => value.AccountType == "Customer" && !value.EmailConfirmed).Count);
        Assert.Equal(1, summary.Reports["UnderReview"]);
        Assert.Equal(0, summary.Reports["Resolved"]);
        Assert.False(summary.Jobs.Initialized);
        await using (var read = database.CreateContext())
        {
            Assert.Equal(await read.Set<OutboxMessage>().LongCountAsync(), summary.Messages.Values.Sum());
            Assert.Equal(0, await read.Database.SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'hangfire.Job', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]").SingleAsync());
        }
        using var pageResponse = await client.GetAsync("/api/v1/admin/operations/outbox?state=Failed");
        var page = (await pageResponse.Content.ReadFromJsonAsync<OutboxOperationalPage>())!;
        var metadata = Assert.Single(page.Items);
        Assert.Equal(message.Id, metadata.Id);
        Assert.Equal("unsupported", metadata.Kind);
        Assert.False(metadata.SupportsRecovery);
        Assert.Equal("delivery.unknown", metadata.FailureCode);
        Assert.Equal(8, Convert.FromBase64String(metadata.RowVersion).Length);
        foreach (var text in new[] { await response.Content.ReadAsStringAsync(), await pageResponse.Content.ReadAsStringAsync() })
            foreach (var secret in new[] { "protectedPayload", "subjectId", "reporter", "password", "otp", "private-", "attachment", scenario.Customer.Email, scenario.Setup.Owner.Email })
                Assert.DoesNotContain(secret, text, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/hangfire")).StatusCode);
    }

    [Fact]
    public async Task Current_Admin_role_is_required_for_reads_and_retry_in_HTTP_and_direct_access()
    {
        await using var factory = AdminOperationsTestData.Factory(database);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var merchant = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var message = await AdminOperationsTestData.FailedAsync(database);
        var input = new OutboxRetryWrite(Convert.ToBase64String(message.RowVersion), "Reviewed transient failure");
        using (var anonymous = factory.CreateHttpsClient())
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/v1/admin/operations")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostBrowserJsonAsync($"/api/v1/admin/operations/outbox/{message.Id}/retry", input)).StatusCode);
        }
        foreach (var account in new[] { customer, merchant })
        {
            using var client = factory.CreateHttpsClient();
            await MerchantTestAccounts.LoginAsync(client, account);
            foreach (var route in new[] { "", "/outbox" })
                Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/v1/admin/operations" + route)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostBrowserJsonAsync($"/api/v1/admin/operations/outbox/{message.Id}/retry", input)).StatusCode);
            Assert.Equal(ErrorKind.Forbidden, (await AdminOperationsTestData.GetAsync(factory, account.Id)).Error!.Kind);
            Assert.Equal(ErrorKind.Forbidden, (await AdminOperationsTestData.RetryAsync(factory, account.Id, message.Id, input)).Error!.Kind);
        }
        using var existingSession = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(existingSession, admin);
        await using (var write = database.CreateContext())
        {
            (await write.Set<ApplicationUser>().SingleAsync(value => value.Id == admin.Id)).EmailConfirmed = false;
            await write.SaveChangesAsync();
        }
        Assert.Equal(ErrorKind.Forbidden, (await AdminOperationsTestData.GetAsync(factory, admin.Id)).Error!.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await AdminOperationsTestData.RetryAsync(factory, admin.Id, message.Id, input)).Error!.Kind);
        Assert.Contains((await existingSession.GetAsync("/api/v1/admin/operations")).StatusCode, new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden });
        await using var read = database.CreateContext();
        Assert.Equal(OutboxState.Failed, (await read.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id)).State);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == message.Id));
    }

    [Fact]
    public async Task HTTP_retry_requires_CSRF_version_and_reason_and_commits_exactly_one_enriched_audit()
    {
        await using var factory = AdminOperationsTestData.Factory(database);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var message = await AdminOperationsTestData.FailedAsync(database);
        var input = new OutboxRetryWrite(Convert.ToBase64String(message.RowVersion), " Reviewed transient failure ");
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, admin);
        var route = $"/api/v1/admin/operations/outbox/{message.Id}/retry";
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(route, input)).StatusCode);
        foreach (var invalid in new[] { input with { Reason = " " }, input with { RowVersion = "invalid" }, input with { Reason = new string('x', 1001) } })
        {
            using var rejected = await client.PostBrowserJsonAsync(route, invalid);
            Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
            Assert.DoesNotContain("errors", await rejected.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        }
        using (var spoofed = await client.PostBrowserJsonAsync(route, new { input.RowVersion, input.Reason, actorId = Guid.NewGuid() }))
            Assert.Equal(HttpStatusCode.BadRequest, spoofed.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostBrowserJsonAsync(route, input)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostBrowserJsonAsync(route, input)).StatusCode);
        await using var read = database.CreateContext();
        var saved = await read.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id);
        Assert.Equal(OutboxState.Pending, saved.State);
        Assert.Equal(0, saved.Attempts);
        Assert.Equal(1, saved.RecoveryAttempts);
        Assert.Null(saved.LastFailureCode);
        var audit = await read.Set<AuditEntry>().SingleAsync(value => value.TargetKind == "Outbox" && value.TargetId == message.Id);
        Assert.Equal(admin.Id, audit.ActorId);
        Assert.Equal("Outbox.Retry", audit.Operation);
        Assert.Equal(input.Reason.Trim(), audit.Reason);
        Assert.Equal("Failed", audit.PreviousState);
        Assert.Equal("Pending", audit.CurrentState);
        Assert.Contains("Failed", audit.PreviousValues!);
        Assert.Contains("Pending", audit.CurrentValues!);
        Assert.DoesNotContain(message.ProtectedPayload, audit.CurrentValues!);
        Assert.DoesNotContain("payload", audit.CurrentValues!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Competing_current_admins_with_the_same_rowversion_only_reset_once_and_write_one_audit()
    {
        await using var factory = AdminOperationsTestData.Factory(database);
        var first = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var second = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var message = await AdminOperationsTestData.FailedAsync(database);
        var input = new OutboxRetryWrite(Convert.ToBase64String(message.RowVersion), "Reviewed concurrent retry");
        var results = await Task.WhenAll(AdminOperationsTestData.RetryAsync(factory, first.Id, message.Id, input),
            AdminOperationsTestData.RetryAsync(factory, second.Id, message.Id, input));
        Assert.Single(results, value => value.IsSuccess);
        Assert.Equal(ErrorKind.Conflict, Assert.Single(results, value => !value.IsSuccess).Error!.Kind);
        await using var read = database.CreateContext();
        Assert.Equal(1, (await read.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id)).RecoveryAttempts);
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == message.Id).ToArrayAsync());
    }

    [Fact]
    public async Task Failure_after_actual_SQL_save_rolls_back_the_retry_and_audit_together()
    {
        var failure = new RejectRecoveryCommit();
        await using var factory = AdminOperationsTestData.Factory(database, failure);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var message = await AdminOperationsTestData.FailedAsync(database);
        Assert.Equal(ErrorKind.Conflict, (await AdminOperationsTestData.RetryAsync(factory, admin.Id, message.Id,
            new(Convert.ToBase64String(message.RowVersion), "Reviewed rollback"))).Error!.Kind);
        Assert.Equal(1, failure.ActualSaves);
        await using var read = database.CreateContext();
        var saved = await read.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id);
        Assert.Equal(OutboxState.Failed, saved.State);
        Assert.Equal(10, saved.Attempts);
        Assert.Equal(0, saved.RecoveryAttempts);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == message.Id));
    }

    [Theory]
    [InlineData("valid")]
    [InlineData("expired")]
    [InlineData("consumed")]
    [InlineData("locked")]
    [InlineData("deleted")]
    [InlineData("rotated")]
    [InlineData("corrupt")]
    public async Task Real_OTP_preflight_never_reactivates_an_expired_cancelled_or_locked_challenge(string state)
    {
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        await using var factory = new IdentityApiFactory(database, clock);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer, false);
        var generation = Guid.NewGuid();
        var otp = factory.Services.GetRequiredService<OtpProtection>();
        var protection = factory.Services.GetRequiredService<PayloadProtection>();
        var challenge = OtpChallenge.Create(customer.Id, OtpPurpose.EmailConfirmation);
        Assert.True(challenge.Issue(generation, otp.Hash(customer.Id, challenge.Purpose, generation, "123456"), clock.GetUtcNow()));
        if (state == "consumed")
            Assert.True(challenge.Consume(true, clock.GetUtcNow()));
        if (state == "locked")
            for (var attempt = 0; attempt < 5; attempt++)
                Assert.False(challenge.Consume(false, clock.GetUtcNow()));
        if (state == "rotated")
        {
            clock.Advance(TimeSpan.FromSeconds(61));
            Assert.True(challenge.Issue(Guid.NewGuid(), "replacement-digest", clock.GetUtcNow()));
        }
        await using (var write = database.CreateContext())
        {
            write.Add(challenge);
            if (state == "deleted")
                (await write.Set<ApplicationUser>().SingleAsync(value => value.Id == customer.Id)).MarkDeleted();
            await write.SaveChangesAsync();
        }
        var payload = state == "corrupt" ? "invalid-protected-payload" : protection.Protect(EmailOtpHandler.MessageKind,
            new EmailOtpPayload(customer.Id, OtpPurpose.EmailConfirmation, generation, customer.Email, "123456"));
        var message = await AdminOperationsTestData.FailedAsync(database, EmailOtpHandler.MessageKind, payload);
        if (state == "expired")
            clock.Advance(TimeSpan.FromMinutes(11));
        var result = await AdminOperationsTestData.RetryAsync(factory, admin.Id, message.Id,
            new(Convert.ToBase64String(message.RowVersion), "OTP eligibility review"));
        Assert.Equal(state == "valid", result.IsSuccess);
        if (state != "valid")
            Assert.Equal(ErrorKind.Conflict, result.Error!.Kind);
        await using var read = database.CreateContext();
        Assert.Equal(state == "valid" ? OutboxState.Pending : OutboxState.Failed,
            (await read.Set<OutboxMessage>().SingleAsync(value => value.Id == message.Id)).State);
        Assert.Equal(state == "valid" ? 1 : 0, await read.Set<AuditEntry>().CountAsync(value => value.TargetId == message.Id));
    }

    [Fact]
    public async Task An_already_accepted_notification_is_not_replayed_by_the_admin_recovery_endpoint()
    {
        var transport = new CaptureNotificationTransport();
        await using var factory = NotificationTestData.Factory(database, transport: transport);
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        await NotificationTestData.ResolveAsync(factory, scenario);
        string payload;
        Guid id;
        await using (var read = database.CreateContext())
        {
            var message = await read.Set<OutboxMessage>().SingleAsync(value => value.Kind == ValidatedReportHandler.MessageKind);
            payload = message.ProtectedPayload;
            id = message.Id;
        }
        await NotificationTestData.PumpAsync(factory);
        Assert.Single(transport.Accepted);
        byte[] version;
        await using (var write = database.CreateContext())
        {
            Assert.NotNull((await write.Set<ReportNotification>().SingleAsync()).SmtpAcceptedAt);
            var message = await write.Set<OutboxMessage>().SingleAsync(value => value.Id == id);
            message.State = OutboxState.Failed;
            message.ProtectedPayload = payload;
            await write.SaveChangesAsync();
            version = message.RowVersion;
        }
        Assert.Equal(ErrorKind.Conflict, (await AdminOperationsTestData.RetryAsync(factory, scenario.Setup.Admin.Id, id,
            new(Convert.ToBase64String(version), "Accepted ledger must not be replayed"))).Error!.Kind);
        Assert.Single(transport.Accepted);
    }

    [Fact]
    public async Task Real_Hangfire_statistics_are_counts_only_and_do_not_expose_failed_job_arguments_or_exceptions()
    {
        await using var factory = new IdentityApiFactory(database, settings: new Dictionary<string, string?> { ["Background:Enabled"] = "true" });
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        factory.Services.GetRequiredService<IBackgroundJobClient>().Create(Job.FromExpression<OutboxPump>(pump => pump.RunAsync(CancellationToken.None)),
            new FailedState(new InvalidOperationException("private-job-exception-sentinel")));
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, admin);
        using var response = await client.GetAsync("/api/v1/admin/operations");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = (await response.Content.ReadFromJsonAsync<AdminOperationsDto>())!;
        var deadline = DateTimeOffset.UtcNow.AddSeconds(10);
        while (result.Jobs.Servers == 0 && DateTimeOffset.UtcNow < deadline)
        {
            await Task.Delay(100);
            result = (await client.GetFromJsonAsync<AdminOperationsDto>("/api/v1/admin/operations"))!;
        }
        Assert.True(result.Jobs.Initialized);
        Assert.True(result.Jobs.Servers >= 1);
        Assert.True(result.Jobs.Failed >= 1);
        var body = await response.Content.ReadAsStringAsync();
        foreach (var secret in new[] { "private-job", "exception", "arguments", "connectionString", "password", "OutboxPump" })
            Assert.DoesNotContain(secret, body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Published_metadata_matches_production_handler_kinds_and_preserves_their_scoped_instances()
    {
        await using var factory = AdminOperationsTestData.Factory(database);
        await using var scope = factory.Services.CreateAsyncScope();
        var metadata = scope.ServiceProvider.GetServices<OutboxHandlerRegistration>().ToArray();
        var handlers = scope.ServiceProvider.GetServices<HawalekNow.Application.Shared.Messaging.IOutboxHandler>().ToArray();
        Assert.Equal(handlers.Select(value => value.Kind).Order(), metadata.Select(value => value.Kind).Order());
        Assert.All(metadata, value => Assert.Same(handlers.Single(handler => handler.Kind == value.Kind), value.Resolve(scope.ServiceProvider)));
    }

    [Fact]
    public async Task Operator_pages_are_stable_bounded_and_reject_numeric_or_unknown_state_filters()
    {
        await using var factory = AdminOperationsTestData.Factory(database);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        for (var index = 0; index < 53; index++)
            await AdminOperationsTestData.FailedAsync(database);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, admin);
        var first = (await client.GetFromJsonAsync<OutboxOperationalPage>("/api/v1/admin/operations/outbox?state=Failed&pageSize=50"))!;
        var repeated = (await client.GetFromJsonAsync<OutboxOperationalPage>("/api/v1/admin/operations/outbox?state=Failed&pageSize=50"))!;
        var second = (await client.GetFromJsonAsync<OutboxOperationalPage>("/api/v1/admin/operations/outbox?state=Failed&pageSize=50&page=2"))!;
        Assert.Equal(53, first.Total);
        Assert.Equal(50, first.Items.Count);
        Assert.Equal(first.Items.Select(value => value.Id), repeated.Items.Select(value => value.Id));
        Assert.Equal(3, second.Items.Count);
        Assert.Equal(53, first.Items.Concat(second.Items).Select(value => value.Id).Distinct().Count());
        Assert.All(first.Items.Concat(second.Items), value => Assert.Equal("test.recoverable.v1", value.Kind));
        Assert.All(first.Items.Concat(second.Items), value => Assert.True(value.SupportsRecovery));
        foreach (var query in new[] { "state=5", "state=Unknown", "page=0", "pageSize=51", "page=100001" })
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/v1/admin/operations/outbox?" + query)).StatusCode);
    }
}
