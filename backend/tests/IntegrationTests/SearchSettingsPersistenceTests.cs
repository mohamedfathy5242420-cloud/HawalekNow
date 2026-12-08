using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchSettingsPersistenceTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Failure_after_sql_save_rolls_back_setting_version_and_audit_then_retry_persists_without_reindex_intent()
    {
        var fault = new FailSearchSettingsSave();
        await using var factory = new IdentityApiFactory(database, configure: services =>
            services.AddDbContext<HawalekDbContext>(options => options.AddInterceptors(fault)));
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        using var scope = factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ISearchSettingsService>();
        var before = (await service.GetAsync(admin.Id, default)).Value;
        fault.Armed = true;
        var failed = await service.UpdateAsync(admin.Id, new(false, before.RowVersion, "rollback test"), default);
        Assert.Equal(ErrorKind.Conflict, failed.Error?.Kind);
        Assert.True(fault.SawAudit);
        await using (var verify = database.CreateContext())
        {
            var row = await verify.Set<SearchSettings>().SingleAsync();
            Assert.True(row.ShowUnavailable);
            Assert.Equal(before.RowVersion, Convert.ToBase64String(row.RowVersion));
            Assert.Empty(await verify.Set<AuditEntry>().Where(value => value.Operation == "Search.Settings.Update").ToArrayAsync());
        }
        Assert.True((await service.UpdateAsync(admin.Id, new(false, before.RowVersion, "retry test"), default)).IsSuccess);
        await using var context = database.CreateContext();
        Assert.False((await context.Set<SearchSettings>().SingleAsync()).ShowUnavailable);
        Assert.Single(await context.Set<AuditEntry>().Where(value => value.Operation == "Search.Settings.Update").ToArrayAsync());
        Assert.Empty(await context.Set<OutboxMessage>().ToArrayAsync());
    }
}
