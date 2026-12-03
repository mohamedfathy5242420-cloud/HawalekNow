
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record MerchantReviewDto(
    Guid Id,
    Guid UserId,
    string? UserName,
    string? Email,
    bool EmailConfirmed,
    string Status,
    string? ReviewReason,
    DateTimeOffset? ReviewedAt,
    string RowVersion);
