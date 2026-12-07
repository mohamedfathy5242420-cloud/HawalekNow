using HawalekNow.Domain.Modules.Search;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HawalekNow.IntegrationTests;

public sealed class SearchSettingsSchemaTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Singleton_defaults_visible_and_migration_reverses_without_removing_full_text()
    {
        await using var context = database.CreateContext();
        var settings = await context.Set<SearchSettings>().AsNoTracking().SingleAsync();
        Assert.Equal(SearchSettings.SingletonId, settings.Id);
        Assert.True(settings.ShowUnavailable);
        Assert.Equal(8, settings.RowVersion.Length);
        Assert.False(context.Database.HasPendingModelChanges());
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlRawAsync("INSERT search.Settings(Id,ShowUnavailable) VALUES(NEWID(),0)"));
        var previous = context.Database.GetMigrations().Single(value => value.EndsWith("_P06FullText", StringComparison.Ordinal));
        await context.GetService<IMigrator>().MigrateAsync(previous);
        Assert.Equal(0, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM sys.tables WHERE object_id=OBJECT_ID('search.Settings')").SingleAsync());
        Assert.Equal(1, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM sys.fulltext_indexes WHERE object_id=OBJECT_ID('search.Documents')").SingleAsync());
        await context.Database.MigrateAsync();
        Assert.True((await context.Set<SearchSettings>().AsNoTracking().SingleAsync()).ShowUnavailable);
    }
}
