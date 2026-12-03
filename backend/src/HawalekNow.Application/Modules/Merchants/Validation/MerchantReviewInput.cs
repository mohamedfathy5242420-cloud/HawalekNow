using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Validation;

public static class MerchantReviewInput
{
    public static bool Version(string? value) =>
        value is not null
        && Convert.TryFromBase64String(
            value,
            new byte[8],
            out var length)
        && length == 8;
    public static bool Write(
        MerchantReviewWrite? value,
        MerchantReviewAction action) =>
        value is not null
        && Enum.IsDefined(action)
        && Version(value.RowVersion)
        && (value.Reason is null || value.Reason.Length <= 1000
        && !value.Reason.Contains('\0'))
        && (action == MerchantReviewAction.Approve || !string.IsNullOrWhiteSpace(value.Reason));
    public static bool Page(int page, int size) => page is >= 1 and <= 100000 && size is >= 1 and <= 100;
    public static bool Status(string? value) =>
        value is null || Enum.GetNames<MerchantApprovalStatus>().Any(name => name.Equals(
                value,
                StringComparison.OrdinalIgnoreCase));
}
