using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Modules.Reports;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.Reports;

public static class ReportReviewTestData
{
    public static ReportReviewService Service(SqlDatabase database, HawalekDbContext context, IFileStorage files, TimeProvider? clock = null) =>
        new(context, new AccountAccess(context, new IdentityStateLock(context)), files, clock ?? TimeProvider.System,
            new ValidatedReportNotifications(context, new OutboxWriter(context, clock ?? TimeProvider.System),
                new PayloadProtection(TestIdentityConfiguration.Create(database.ConnectionString, database.IdentifierKey)),
                new ReportNotificationLock(context), clock ?? TimeProvider.System));

    public static async Task<ReportReceipt> CreateAsync(IdentityApiFactory factory, Guid customerId, Guid productId, byte[]? image = null)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<IReportService>().CreateProductAsync(customerId, productId,
            "WrongPrice", "private-report-note", image is null ? null : new MemoryStream(image), default);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
