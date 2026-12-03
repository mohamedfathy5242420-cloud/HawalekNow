namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductListItemDto(
    Guid Id,
    Guid StoreId,
    Guid? CategoryId,
    string Name,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastUpdatedAt,
    string RowVersion,
    ProductImageDto? PrimaryImage,
    bool IsHidden,
    string? HiddenReason);
