using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.Application.Modules.Catalog.Validation;

public static class CatalogInput
{
    public static bool Name(string value)
    {
        try
        {
            _ = CatalogNames.Key(value);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    public static bool Version(string? value) =>
        value is not null
        && Convert.TryFromBase64String(
            value,
            new byte[8],
            out var size)
        && size == 8;
    public static bool Page(int page, int pageSize) => page is >= 1 and <= 100_000 && pageSize is >= 1 and <= 100;
    public static bool Language(string value) => value is "ar" or "en";
}
