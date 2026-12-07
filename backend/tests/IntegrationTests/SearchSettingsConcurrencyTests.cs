using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Domain.Shared.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchSettingsConcurrencyTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Concurrent_writers_with_same_version_have_one_winner_and_one_audit()
    {
        await using var factory = new IdentityApiFactory(database);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        using var first = factory.Services.CreateScope();
        using var second = factory.Services.CreateScope();
        var one = first.ServiceProvider.GetRequiredService<ISearchSettingsService>();
        var two = second.ServiceProvider.GetRequiredService<ISearchSettingsService>();
        var before = (await one.GetAsync(admin.Id, default)).Value;
        var write = new SearchSettingsWrite(false, before.RowVersion, "concurrent test");
        var results = await Task.WhenAll(one.UpdateAsync(admin.Id, write, default), two.UpdateAsync(admin.Id, write, default));
        Assert.Single(results, value => value.IsSuccess);
        Assert.Single(results, value => value.Error?.Kind == ErrorKind.Conflict);
        await using var context = database.CreateContext();
        Assert.False((await context.Set<SearchSettings>().SingleAsync()).ShowUnavailable);
        Assert.Single(await context.Set<AuditEntry>().Where(value => value.Operation == "Search.Settings.Update").ToArrayAsync());
    }
}
