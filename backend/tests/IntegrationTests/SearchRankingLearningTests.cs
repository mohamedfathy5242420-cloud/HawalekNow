using System.Text.Json;
using HawalekNow.Domain.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace HawalekNow.IntegrationTests;

public sealed class SearchRankingLearningTests(SqlDatabase database, ITestOutputHelper output) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Arabic_English_AND_OR_and_phrase_queries_have_measured_ranks_on_a_fixed_corpus()
    {
        await using var context = database.CreateContext();
        var samples = new[]
        {
            (Id: Guid.CreateVersion7(), Label: "ArabicCotton", Name: "تيشرت قطن", Text: "تيشرت قطن"),
            (Id: Guid.CreateVersion7(), Label: "MixedCotton", Name: "تيشرت", Text: "تيشرت cotton"),
            (Id: Guid.CreateVersion7(), Label: "EnglishCotton", Name: "cotton", Text: "cotton"),
            (Id: Guid.CreateVersion7(), Label: "Unrelated", Name: "spare", Text: "قطعة غيار")
        };
        foreach (var sample in samples)
            context.Add(SearchDocument.Create(sample.Id, "Product", sample.Name, sample.Text));
        await context.SaveChangesAsync();
        await FullTextProbe.WaitAsync(context, "\"تيشرت\"", 2);
        await FullTextProbe.WaitAsync(context, "\"cotton\"", 2);
        var queries = new[] { "\"تيشرت\"", "\"cotton\"", "\"تيشرت\" AND \"cotton\"", "\"تيشرت\" OR \"cotton\"", "\"تيشرت قطن\"" };
        var counts = new List<int>();
        foreach (var query in queries)
        {
            var rows = await context.Database.SqlQuery<FullTextRankRow>($"""
                SELECT d.SourceId,r.[RANK] AS [Rank]
                FROM CONTAINSTABLE(search.Documents,(NameText,SearchText),{query},LANGUAGE 0) r
                JOIN search.Documents d ON d.Id=r.[KEY]
                """).OrderByDescending(value => value.Rank).ThenBy(value => value.SourceId).ToArrayAsync();
            Assert.All(rows, value => Assert.InRange(value.Rank, 1, 1000));
            Assert.DoesNotContain(rows, value => value.SourceId == samples[3].Id);
            counts.Add(rows.Length);
            output.WriteLine("P06_RANK " + JsonSerializer.Serialize(new { query, rows = rows.Select(value => new { label = samples.Single(sample => sample.Id == value.SourceId).Label, rank = value.Rank }) }));
        }
        Assert.Equal(new[] { 2, 2, 1, 3, 1 }, counts);
    }
}
