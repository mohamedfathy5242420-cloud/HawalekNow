using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class ReportReviewPagingTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Admin_queue_is_bounded_and_stable_with_timestamp_ties()
    {
        await using var factory = new IdentityApiFactory(database);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var now = DateTimeOffset.UtcNow;
        await using (var context = database.CreateContext())
        {
            context.AddRange(Enumerable.Range(0, 51).Select(_ => Report.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Other", null, null, now)));
            await context.SaveChangesAsync();
        }
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IReportReviewService>();
        var first = (await service.ListAsync(admin.Id, 1, 50, default)).Value;
        var again = (await service.ListAsync(admin.Id, 1, 50, default)).Value;
        var second = (await service.ListAsync(admin.Id, 2, 50, default)).Value;
        Assert.Equal(50, first.Items.Length);
        Assert.True(first.HasMore);
        Assert.Single(second.Items);
        Assert.False(second.HasMore);
        Assert.Equal(first.Items.Select(value => value.Id), again.Items.Select(value => value.Id));
        Assert.Empty(first.Items.Select(value => value.Id).Intersect(second.Items.Select(value => value.Id)));
        Assert.Empty((await service.ListAsync(admin.Id, 100000, 50, default)).Value.Items);
    }
}
