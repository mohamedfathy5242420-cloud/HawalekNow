using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Search;

namespace HawalekNow.Application.Modules.Search.Validation;

public static class SynonymInput
{
    public static bool Version(string? value) =>
        value is not null
        && Convert.TryFromBase64String(
            value,
            new byte[8],
            out var size)
        && size == 8;
    public static bool Valid(SynonymWrite? value)
    {
        if (value is null || value.Terms.IsDefault)
            return false;
        try
        {
            _ = SynonymText.Name(value.NameAr);
            _ = SynonymText.Name(value.NameEn);
            _ = SynonymText.Keys(value.Terms);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
