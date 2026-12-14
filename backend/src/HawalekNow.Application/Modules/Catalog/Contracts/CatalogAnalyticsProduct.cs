namespace HawalekNow.Application.Modules.Catalog.Contracts;

public sealed class CatalogAnalyticsProduct
{
    public Guid Id { get; init; }
    public Guid StoreId { get; init; }
    public string Name { get; init; } = "";
    public string Status { get; init; } = "";
    public bool IsHidden { get; init; }
    public bool IsDeleted { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
