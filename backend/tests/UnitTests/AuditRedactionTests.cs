using HawalekNow.Application.Shared.Auditing;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Reports;
using HawalekNow.Infrastructure.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.UnitTests;

public sealed class AuditRedactionTests
{
    [Fact]
    public void Explicit_allowlists_exclude_credentials_payloads_and_private_report_data()
    {
        using var context = Context();
        var user = ApplicationUser.Create(AccountType.Customer, "private-username", "private-email@example.invalid");
        user.PasswordHash = "private-password-hash";
        user.SecurityStamp = "private-security-stamp";
        var reporter = Guid.NewGuid();
        var image = Guid.NewGuid().ToString("N");
        context.Add(user);
        context.Add(Report.Create(reporter, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "WrongPrice", "private-report-note", image, DateTimeOffset.UtcNow));
        context.Add(new OutboxMessage { ProtectedPayload = "private-protected-payload" });
        var actor = new AuditContext();
        actor.InitializeAdmin(Guid.NewGuid());
        new AuditService([new AccountAuditChanges(), new ReportAuditChanges()], actor, TimeProvider.System).Capture(context);
        var rows = context.ChangeTracker.Entries<AuditEntry>().Select(value => value.Entity).ToArray();
        Assert.Equal(2, rows.Length);
        var values = string.Join("", rows.Select(value => value.PreviousValues + value.CurrentValues));
        foreach (var secret in new[] { user.PasswordHash, user.SecurityStamp, user.UserName, user.Email, reporter.ToString("N"), image, "private-report-note", "private-protected-payload" })
            Assert.DoesNotContain(secret!, values);
        Assert.Contains("EmailConfirmed", values);
        Assert.Contains("Status", values);
        Assert.Throws<InvalidOperationException>(() => AuditSnapshots.Capture<ApplicationUser>(context, "Account", "Id", "PasswordHash").ToArray());
    }

    [Fact]
    public void Interceptor_enriches_the_explicit_record_instead_of_duplicating_it_on_save_retry()
    {
        using var context = Context();
        var activity = Activity.Create("نشاط", "Activity");
        var entry = AuditEntry.Record(Guid.NewGuid(), "Activity.Create", "Activity", activity.Id, "approved reason", DateTimeOffset.UtcNow);
        context.Add(activity);
        context.Add(entry);
        var actor = new AuditContext();
        actor.InitializeAdmin(entry.ActorId);
        var service = new AuditService([new CatalogAuditChanges()], actor, TimeProvider.System);
        service.Capture(context);
        service.Capture(context);
        Assert.Single(context.ChangeTracker.Entries<AuditEntry>());
        Assert.Equal("approved reason", entry.Reason);
        Assert.Equal("Activity.Create", entry.Operation);
        Assert.Empty(AuditService.ReadValues(entry.PreviousValues)!);
        Assert.Contains("Activity", AuditService.ReadValues(entry.CurrentValues)!.Values);
    }

    [Fact]
    public void Merchant_hours_and_logo_presence_are_explicit_values_without_storage_keys()
    {
        using var context = Context();
        Assert.True(StoreDetails.TryCreate("Store", "01012345678", null, null, null, null, out var details));
        var store = Store.Create(Guid.NewGuid(), Guid.NewGuid(), details!);
        var key = Guid.NewGuid().ToString("N");
        store.SetLogo(key);
        Assert.True(BranchDetails.TryCreate("Branch", "Branch", "Public address", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 30, 31, null, null, true, out var branchDetails));
        var branch = MerchantBranch.Create(store.Id, branchDetails!, WeeklyHours.AllClosed);
        context.Add(store);
        context.Add(branch);
        var actor = new AuditContext();
        actor.InitializeAdmin(Guid.NewGuid());
        new AuditService([new MerchantAuditChanges()], actor, TimeProvider.System).Capture(context);
        var rows = context.ChangeTracker.Entries<AuditEntry>().Select(value => value.Entity).ToArray();
        var storeAudit = Assert.Single(rows, value => value.TargetKind == "Store");
        var branchAudit = Assert.Single(rows, value => value.TargetKind == "MerchantBranch");
        Assert.Contains("HasLogo", storeAudit.CurrentValues!);
        Assert.DoesNotContain(key, storeAudit.CurrentValues!);
        Assert.Contains("Hours.0.Closed", branchAudit.CurrentValues!);
        Assert.Contains("Latitude", branchAudit.CurrentValues!);
    }

    private static HawalekDbContext Context() => new(new DbContextOptionsBuilder<HawalekDbContext>()
        .UseSqlServer("Server=unused.invalid;Database=AuditUnitOnly;Integrated Security=True", sql => sql.UseNetTopologySuite()).Options);
}
