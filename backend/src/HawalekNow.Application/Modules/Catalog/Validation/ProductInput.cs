using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.Application.Modules.Catalog.Validation;

public static class ProductInput
{
    public static bool Version(string? value)
    {
        if (value is null || value.Length != 12)
            return false;
        Span<byte> bytes = stackalloc byte[8];
        return Convert.TryFromBase64String(
            value,
            bytes,
            out var count)
            && count == 8
            && Convert.ToBase64String(bytes) == value;
    }

    public static bool Text(
        string? name,
        string? details,
        string? notes,
        Guid? categoryId) =>
        categoryId != Guid.Empty
        && ProductText.TryCreate(
            name,
            details,
            notes,
            out _);
    public static bool Availability(string? value) =>
        Enum.GetNames<ProductAvailability>().Any(name => name.Equals(
                value,
                StringComparison.OrdinalIgnoreCase));
    public static bool Listing(ProductListingWrite? value) =>
        value is not null
        && Version(value.ProductRowVersion)
        && (value.ListingRowVersion is null || Version(value.ListingRowVersion))
        && value.Price is >= 0 and <= 9999999999999999.99m
        && decimal.Round(
            value.Price.Value,
            2) == value.Price.Value
        && Availability(value.Availability);
}
