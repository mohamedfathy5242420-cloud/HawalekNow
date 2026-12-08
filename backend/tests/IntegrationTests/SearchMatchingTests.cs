using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Modules.Search;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class SearchMatchingTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Product_name_outranks_body_and_active_administrative_synonyms_expand_both_languages()
    {
        await using var context = database.CreateContext();
        var name = Guid.CreateVersion7();
        var body = Guid.CreateVersion7();
        var arabic = Guid.CreateVersion7();
        context.AddRange(SearchDocument.Create(name, "Product", "cotton", "basic"),
            SearchDocument.Create(body, "Product", "other", "cotton cotton cotton"),
            SearchDocument.Create(arabic, "Product", "تيشرت", "قطن"));
        var group = SynonymGroup.Create("ملابس", "Clothing", true);
        context.Add(group);
        foreach (var term in new[] { "cotton", "تيشرت", "تي شيرت", "T-shirt" })
            context.Add(SynonymTerm.Create(group.Id, term));
        await context.SaveChangesAsync();
        await FullTextProbe.WaitAsync(context, "\"cotton\"", 1);
        await FullTextProbe.WaitAsync(context, "\"قطن\"", 1);
        var matcher = new SearchMatcher(context);
        var english = await (await matcher.MatchAsync("T-shirt", CancellationToken.None)).ToArrayAsync();
        Assert.Equal(3, english.Length);
        Assert.True(english.Single(value => value.SourceId == name).Score > english.Single(value => value.SourceId == body).Score);
        var arabicRows = await (await matcher.MatchAsync("تي شيرت", CancellationToken.None)).ToArrayAsync();
        Assert.Equal(3, arabicRows.Length);
        group.Edit(group.NameAr, group.NameEn, false);
        await context.SaveChangesAsync();
        Assert.Empty(await (await matcher.MatchAsync("T-shirt", CancellationToken.None)).ToArrayAsync());
        var direct = await (await matcher.MatchAsync("cotton", CancellationToken.None)).ToArrayAsync();
        Assert.Equal(2, direct.Length);
        Assert.True(direct.Single(value => value.SourceId == name).Score > direct.Single(value => value.SourceId == body).Score);
        Assert.Empty(await (await matcher.MatchAsync("cotton\" OR \"x*;--", CancellationToken.None)).ToArrayAsync());
        Assert.Equal(3, await context.Set<SearchDocument>().CountAsync());
    }
}
