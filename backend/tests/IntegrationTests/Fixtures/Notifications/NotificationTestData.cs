using HawalekNow.Application.Modules.Notifications.Abstractions;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.Reports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.IntegrationTests.Fixtures.Notifications;

public static class NotificationTestData
{
    public static IdentityApiFactory Factory(SqlDatabase database, TimeProvider? clock = null,
        INotificationEmailTransport? transport = null, bool background = false, int? smtpPort = null) =>
        new(database, clock, services =>
        {
            if (transport is not null)
            {
                services.RemoveAll<INotificationEmailTransport>();
                services.AddSingleton(transport);
            }
        }, new Dictionary<string, string?>
        {
            ["FileStorage:Root"] = StoreTestData.Root(),
            ["Background:Enabled"] = background.ToString(),
            ["Email:SmtpPort"] = (smtpPort ?? MailpitProbe.SmtpPort).ToString(System.Globalization.CultureInfo.InvariantCulture)
        });

    public static async Task<NotificationScenario> ReadyAsync(SqlDatabase database, IdentityApiFactory factory, bool pickup = false)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        await using var scope = factory.Services.CreateAsyncScope();
        var reports = scope.ServiceProvider.GetRequiredService<IReportService>();
        var created = pickup
            ? await reports.CreatePickupPointAsync(customer.Id, setup.Branches[0].Id, "UnsafeLocation", "private-report-note", null, default)
            : await reports.CreateProductAsync(customer.Id, setup.Product.Id, "WrongPrice", "private-report-note", new MemoryStream(StorageTestImages.Png()), default);
        Assert.True(created.IsSuccess);
        var reviews = scope.ServiceProvider.GetRequiredService<IReportReviewService>();
        var open = (await reviews.GetAsync(setup.Admin.Id, created.Value.Id, default)).Value;
        var underReview = await reviews.ReviewAsync(setup.Admin.Id, open.Id, "UnderReview", open.RowVersion, "private-admin-start-reason", default);
        Assert.True(underReview.IsSuccess);
        return new(setup, customer, created.Value, underReview.Value.RowVersion);
    }

    public static async Task ResolveAsync(IdentityApiFactory factory, NotificationScenario scenario)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        Assert.True((await scope.ServiceProvider.GetRequiredService<IReportReviewService>().ReviewAsync(scenario.Setup.Admin.Id,
            scenario.Report.Id, "Resolved", scenario.Version, "private-admin-resolution-reason", default)).IsSuccess);
    }

    public static async Task PumpAsync(IdentityApiFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(default);
    }

    public static ValidatedReportHandler Handler(SqlDatabase database, HawalekDbContext context,
        INotificationEmailTransport transport, TimeProvider clock) => new(context,
            new PayloadProtection(TestIdentityConfiguration.Create(database.ConnectionString, database.IdentifierKey)),
            new AccountAccess(context, new IdentityStateLock(context)), transport, new ReportNotificationLock(context), clock);
}
