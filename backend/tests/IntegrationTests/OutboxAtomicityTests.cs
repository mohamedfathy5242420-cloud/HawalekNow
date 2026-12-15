using HawalekNow.Application.Modules.Notifications.Contracts;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class OutboxAtomicityTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task Intent_requires_transaction_and_rollback_removes_saved_intent()
    {
        var id = Guid.CreateVersion7();
        await using (var context = database.CreateContext())
        {
            var writer = new OutboxWriter(context, TimeProvider.System);
            Assert.Throws<InvalidOperationException>(() => writer.Add("test.v1", "protected"));
            await using var transaction = await context.BeginAsync();
            Assert.Equal(id, writer.Add("test.v1", "protected", intentId: id));
            await context.SaveChangesAsync();
            Assert.True(await context.Set<OutboxMessage>().AnyAsync(value => value.Id == id));
            // Disposal rolls back the actual saved SQL row.
        }
        await using var read = database.CreateContext();
        Assert.False(await read.Set<OutboxMessage>().AnyAsync());
    }

    [Fact]
    public async Task Lost_commit_ack_and_concurrent_replays_converge_on_the_committed_intention()
    {
        await using var factory = NotificationTestData.Factory(database, transport: new CaptureNotificationTransport());
        var scenario = await NotificationTestData.ReadyAsync(database, factory);
        // The real SQL commit succeeds; the caller loses its acknowledgement afterwards.
        await Assert.ThrowsAsync<IOException>(async () =>
        {
            await NotificationTestData.ResolveAsync(factory, scenario);
            throw new IOException("Simulated loss after actual SQL commit.");
        });
        async Task RetryAsync()
        {
            await using var scope = factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<HawalekDbContext>();
            await using var transaction = await context.BeginAsync();
            await scope.ServiceProvider.GetRequiredService<IValidatedReportNotifications>()
                .AddInsideTransactionAsync(scenario.Report.Id, scenario.Setup.Owner.Id, scenario.Setup.Product.Id, "Product", default);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        await Task.WhenAll(RetryAsync(), RetryAsync());
        await using var read = database.CreateContext();
        var notification = await read.Set<ReportNotification>().SingleAsync();
        Assert.Equal(scenario.Report.Id, notification.MessageId);
        Assert.Equal(notification.MessageId, (await read.Set<OutboxMessage>().SingleAsync(value => value.Id == notification.MessageId)).Id);
        Assert.Equal(1, await read.Set<OutboxMessage>().CountAsync(value => value.Id == notification.MessageId));
    }
}
