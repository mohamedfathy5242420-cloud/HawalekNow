using System.Diagnostics;
using Hangfire;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public static class PerformanceJobs
{
    public static async Task<object> MeasureAsync(SqlDatabase database, IdentityApiFactory preparation,
        PerformanceDataset data, IReadOnlyDictionary<string, string?> settings)
    {
        await CreateIntentAsync(preparation, data, 0);
        var background = new Dictionary<string, string?>(settings) { ["Background:Enabled"] = "true" };
        await using (var warmup = new TestHttpsClient(database, settings: background))
            await WaitAcceptedAsync(database, 1, 120);
        var ids = new List<Guid>();
        for (var index = 0; index < 25; index++)
            ids.Add(await CreateIntentAsync(preparation, data, index));
        var timer = Stopwatch.StartNew();
        await using var worker = new TestHttpsClient(database, settings: background);
        await WaitAcceptedAsync(database, 26, 90);
        timer.Stop();
        var elapsed = timer.Elapsed.TotalMilliseconds;
        await using var read = database.CreateContext();
        var notifications = await read.Set<ReportNotification>().AsNoTracking().Where(value => ids.Contains(value.ReportId)).ToArrayAsync();
        Assert.Equal(25, notifications.Length);
        Assert.All(notifications, notification => Assert.NotNull(notification.SmtpAcceptedAt));
        var messageIds = notifications.Select(value => value.MessageId).ToArray();
        Assert.Equal(25, await read.Set<OutboxMessage>().CountAsync(value => messageIds.Contains(value.Id) && value.State == OutboxState.Sent));
        var mail = await MailpitProbe.MessagesAsync(data.Owners[0].Email);
        foreach (var id in ids)
            Assert.Single(mail, text => text.Contains(id.ToString("N"), StringComparison.Ordinal));
        var jobs = worker.Factory.Services.GetRequiredService<IBackgroundJobClient>();
        var storage = worker.Factory.Services.GetRequiredService<JobStorage>();
        await SearchJobAsync(jobs, storage);
        var samples = new List<double>();
        for (var index = 0; index < 5; index++)
            samples.Add(await SearchJobAsync(jobs, storage));
        Assert.Equal(300, await read.Set<SearchDocument>().CountAsync(value => value.Kind == "Product"));
        var search = new PerformanceMeasurement("SearchReconciliationJob", 1, 1, 5, samples.ToArray(),
            samples.Max(), samples.Max(), samples.Sum(), 5000 / samples.Sum(), 0, 5000, 10000, 0.2);
        return new
        {
            outbox = new
            {
                warmup = 1,
                messages = 25,
                smtpAccepted = 25,
                sent = 25,
                errors = 0,
                elapsedMs = elapsed,
                throughput = 25000 / elapsed,
                maximumMs = 25000,
                minimumThroughput = 1,
                includesWorkerStartupAndQueue = true,
                passed = elapsed <= 25000 && 25000 / elapsed >= 1
            },
            search
        };
    }

    private static async Task<Guid> CreateIntentAsync(IdentityApiFactory factory, PerformanceDataset data, int index)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var created = await scope.ServiceProvider.GetRequiredService<IReportService>().CreateProductAsync(data.Customer.Id,
            data.Products[index].Id, "WrongPrice", "Synthetic performance report", null, default);
        Assert.True(created.IsSuccess);
        var reviews = scope.ServiceProvider.GetRequiredService<IReportReviewService>();
        var open = (await reviews.GetAsync(data.Admin.Id, created.Value.Id, default)).Value;
        var underReview = await reviews.ReviewAsync(data.Admin.Id, open.Id, "UnderReview", open.RowVersion, "Synthetic warmup or batch", default);
        Assert.True(underReview.IsSuccess);
        Assert.True((await reviews.ReviewAsync(data.Admin.Id, open.Id, "Resolved", underReview.Value.RowVersion, "Synthetic confirmed report", default)).IsSuccess);
        return open.Id;
    }

    private static async Task WaitAcceptedAsync(SqlDatabase database, int count, int budgetSeconds)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(budgetSeconds);
        while (true)
        {
            await using var context = database.CreateContext();
            var completed = await (from notification in context.Set<ReportNotification>()
                                   join message in context.Set<OutboxMessage>() on notification.MessageId equals message.Id
                                   where notification.SmtpAcceptedAt != null && message.State == OutboxState.Sent
                                   select notification.ReportId).CountAsync();
            if (completed == count)
                return;
            Assert.True(DateTimeOffset.UtcNow < deadline, "Real worker did not finish the controlled notification batch.");
            await Task.Delay(100);
        }
    }

    private static async Task<double> SearchJobAsync(IBackgroundJobClient jobs, JobStorage storage)
    {
        var timer = Stopwatch.StartNew();
        var id = jobs.Enqueue<SearchProjection>(job => job.RefreshAsync(CancellationToken.None));
        using var connection = storage.GetConnection();
        var deadline = DateTimeOffset.UtcNow.AddSeconds(15);
        while (true)
        {
            var state = connection.GetJobData(id)?.State;
            Assert.NotEqual("Failed", state);
            if (state == "Succeeded")
                return timer.Elapsed.TotalMilliseconds;
            Assert.True(DateTimeOffset.UtcNow < deadline, "Real search job exceeded the observation budget.");
            await Task.Delay(100);
        }
    }
}
