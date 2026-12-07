using System.Globalization;
using System.Text;

namespace HawalekNow.Domain.Modules.Search;

public static class SearchText
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "";
        var result = new StringBuilder();
        var separator = false;
        foreach (var rune in value.Normalize(NormalizationForm.FormKD).EnumerateRunes())
        {
            var category = Rune.GetUnicodeCategory(rune);
            if (category is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark || rune.Value == 0x640)
                continue;
            if (!Rune.IsLetterOrDigit(rune))
            {
                separator = result.Length > 0;
                continue;
            }
            if (separator)
                result.Append(' ');
            separator = false;
            var code = rune.Value;
            if (code is >= 0x660 and <= 0x669)
                code = '0' + code - 0x660;
            else if (code is >= 0x6f0 and <= 0x6f9)
                code = '0' + code - 0x6f0;
            else if (code == 0x649)
                code = 0x64a;
            result.Append(Rune.ToLowerInvariant(new Rune(code)).ToString());
        }
        return result.ToString().Normalize(NormalizationForm.FormC);
    }

    public static string Combine(params string?[] values) => Normalize(string.Join(' ', values.Where(value => !string.IsNullOrWhiteSpace(value))));
}
