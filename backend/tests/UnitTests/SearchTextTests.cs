using HawalekNow.Domain.Modules.Search;

namespace HawalekNow.UnitTests;

public sealed class SearchTextTests
{
    [Theory]
    [InlineData("  إِلـكترونيات  أَصلية ١٢٣ ", "الكترونيات اصلية 123")]
    [InlineData("T-Shirt  ＸＬ\r\nCotton", "t shirt xl cotton")]
    [InlineData("على ى", "علي ي")]
    [InlineData("\" OR 1=1;--", "or 1 1")]
    public void Normalization_is_deterministic_and_preserves_original_input(string original, string expected)
    {
        var copy = original;
        Assert.Equal(expected, SearchText.Normalize(original));
        Assert.Equal(expected, SearchText.Normalize(expected));
        Assert.Equal(copy, original);
    }

    [Fact]
    public void Combines_reference_text_without_changing_source_values()
    {
        Assert.Equal("منتج تفاصيل ملاحظات تصنيف متجر", SearchText.Combine("منتج", "تفاصيل", "ملاحظات", "تصنيف", "متجر"));
        Assert.Equal("", SearchText.Normalize(null));
    }
}
