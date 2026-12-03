using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Validation;

public static class ActivityChangeInput
{
    public static bool Write(ActivityChangeWrite? value) =>
        value is not null
        && value.ActivityId != Guid.Empty
        && MerchantReviewInput.Version(value.StoreRowVersion)
        && StoreActivityChange.ValidReason(value.Reason);
    public static bool Review(
        ActivityChangeReviewWrite? value,
        bool approve) =>
        value is not null
        && MerchantReviewInput.Version(value.RowVersion)
        && MerchantReviewInput.Version(value.StoreRowVersion)
        && StoreActivityChange.ValidReason(value.Reason)
        && (approve || !string.IsNullOrWhiteSpace(value.Reason));
    public static bool Status(string? value) =>
        value is null || Enum.GetNames<ActivityChangeStatus>().Any(name => name.Equals(
                value,
                StringComparison.OrdinalIgnoreCase));
}
