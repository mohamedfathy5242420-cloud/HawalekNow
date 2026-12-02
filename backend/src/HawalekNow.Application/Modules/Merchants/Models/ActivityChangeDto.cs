
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record ActivityChangeDto(
    Guid Id,
    Guid StoreId,
    Guid PreviousActivityId,
    Guid RequestedActivityId,
    Guid CurrentActivityId,
    string Status,
    Guid RequestedBy,
    DateTimeOffset RequestedAt,
    string? RequestReason,
    Guid? ReviewedBy,
    DateTimeOffset? ReviewedAt,
    string? ReviewReason,
    string RowVersion,
    string StoreRowVersion);
