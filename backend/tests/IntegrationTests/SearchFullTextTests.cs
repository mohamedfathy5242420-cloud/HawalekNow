using HawalekNow.Domain.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HawalekNow.IntegrationTests;

public sealed class SearchFullTextTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Migration_installs_neutral_index_and_reverses_without_losing_original_projection_data()
    {
        await using var context = database.CreateContext();
        Assert.Equal(1, await context.Database.SqlQueryRaw<int>("SELECT CONVERT(int,FULLTEXTSERVICEPROPERTY('IsFullTextInstalled')) AS [Value]").SingleAsync());
        Assert.Equal(3, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM sys.fulltext_languages WHERE lcid IN(0,1025,1033)").SingleAsync());
        Assert.Equal(2, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM sys.fulltext_index_columns WHERE object_id=OBJECT_ID('search.Documents') AND language_id=0").SingleAsync());
        var id = Guid.CreateVersion7();
        context.Add(SearchDocument.Create(id, "Product", "تيشرت cotton", "تيشرت cotton"));
        await context.SaveChangesAsync();
        await FullTextProbe.WaitAsync(context, "\"تيشرت\"", 1);
        await FullTextProbe.WaitAsync(context, "\"cotton\"", 1);
        Assert.Equal(1, await context.Database.SqlQueryRaw<int>("SELECT CONVERT(int,FULLTEXTCATALOGPROPERTY('HawalekSearch','AccentSensitivity')) AS [Value]").SingleAsync());
        var tokens = await context.Database.SqlQueryRaw<string>("SELECT display_term AS [Value] FROM sys.dm_fts_parser(N'\"تيشرت cotton\"',0,NULL,1)").ToArrayAsync();
        // display_term is the engine's canonical representation, not the original Arabic spelling.
        // Assert actual retrieval and non-equivalence of different dotted letters instead.
        Assert.Contains(tokens, value => value.Any(character => character is >= '\u0600' and <= '\ufeff'));
        Assert.Contains("cotton", tokens);
        Assert.Equal(0, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM CONTAINSTABLE(search.Documents,SearchText,N'\"ةىشرة\"',LANGUAGE 0)").SingleAsync());
        var projectionMigration = context.Database.GetMigrations().Single(value => value.EndsWith("_P06SearchProjection", StringComparison.Ordinal));
        await context.GetService<IMigrator>().MigrateAsync(projectionMigration);
        Assert.Equal(0, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM sys.fulltext_indexes WHERE object_id=OBJECT_ID('search.Documents')").SingleAsync());
        Assert.True(await context.Set<SearchDocument>().AnyAsync(value => value.SourceId == id));
        await context.Database.MigrateAsync();
        await FullTextProbe.WaitAsync(context, "\"تيشرت\"", 1);
        Assert.False(context.Database.HasPendingModelChanges());
    }
}
