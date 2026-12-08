using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Modules.Search.Validation;

namespace HawalekNow.UnitTests;

public sealed class SearchSettingsInputTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Valid_boolean_values_require_eight_byte_version_and_reason(bool show)
    {
        var value = new SearchSettingsWrite(show, "AAAAAAAAAAA=", "سبب التغيير");
        Assert.True(SearchSettingsInput.Valid(value));
        Assert.False(SearchSettingsInput.Valid(null));
        Assert.False(SearchSettingsInput.Valid(value with { RowVersion = "bad" }));
        Assert.False(SearchSettingsInput.Valid(value with { Reason = " " }));
        Assert.False(SearchSettingsInput.Valid(value with { Reason = new string('a', 1001) }));
        Assert.False(SearchSettingsInput.Valid(value with { Reason = "a\0b" }));
    }
}
