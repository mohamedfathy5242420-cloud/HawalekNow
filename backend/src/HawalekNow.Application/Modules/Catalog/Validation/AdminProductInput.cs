using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.Application.Modules.Catalog.Validation;

public static class AdminProductInput
{
    public static bool Create(AdminProductCreateWrite? value) =>
        value is not null
        && Product.AdminReason(value.Reason)
        && value.Details is { } details
        && ProductInput.Text(
            details.Name,
            details.Details,
            details.Notes,
            details.CategoryId);
    public static bool Update(AdminProductUpdateWrite? value) =>
        value is not null
        && Product.AdminReason(value.Reason)
        && value.Details is { } details
        && ProductInput.Version(details.RowVersion)
        && ProductInput.Text(
            details.Name,
            details.Details,
            details.Notes,
            details.CategoryId);
    public static bool Listing(AdminProductListingWrite? value) =>
        value is not null
        && Product.AdminReason(value.Reason)
        && ProductInput.Listing(value.Details);
    public static bool RemoveListing(AdminProductListingRemoveWrite? value) =>
        value is not null
        && Product.AdminReason(value.Reason)
        && value.Details is { } details
        && ProductInput.Version(details.ProductRowVersion)
        && ProductInput.Version(details.ListingRowVersion);
    public static bool Version(AdminProductVersionWrite? value) =>
        value is not null
        && ProductInput.Version(value.RowVersion)
        && Product.AdminReason(value.Reason);
    public static bool Page(int page, int pageSize) => page is >= 1 and <= 100000 && pageSize is >= 1 and <= 50;
}
