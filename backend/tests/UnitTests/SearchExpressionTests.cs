using HawalekNow.Domain.Modules.Search;

namespace HawalekNow.UnitTests;

public sealed class SearchExpressionTests
{
    [Fact]
    public void User_operators_quotes_wildcards_and_sql_become_only_quoted_tokens()
    {
        var expression = Assert.Single(SearchExpression.Build("cotton\" OR \"x*;--", ["تيشرت", "T-shirt"]));
        Assert.Equal("(\"cotton\" AND \"or\" AND \"x\") OR (\"t shirt\") OR (\"تيشرت\")", expression);
        Assert.DoesNotContain('*', expression);
        Assert.DoesNotContain(';', expression);
        Assert.DoesNotContain("--", expression);
    }

    [Fact]
    public void All_one_hundred_long_administrative_terms_survive_bounded_chunks()
    {
        var terms = Enumerable.Range(0, 100).Select(index => new string('a', 75) + index).ToArray();
        var chunks = SearchExpression.Build("تيشرت", terms);
        Assert.True(chunks.Count > 1);
        Assert.All(chunks, value => Assert.InRange(value.Length, 1, 3500));
        foreach (var term in terms)
            Assert.Contains(chunks, chunk => chunk.Contains('"' + term + '"', StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("***")]
    [InlineData("x\0y")]
    [InlineData("one two three four five six seven eight nine ten eleven twelve thirteen")]
    public void Rejects_empty_tokens_controls_and_excessive_complexity(string input) => Assert.False(SearchExpression.Valid(input));

    [Fact]
    public void Empty_text_is_discovery_without_a_full_text_expression() => Assert.Empty(SearchExpression.Build(null, []));
}
