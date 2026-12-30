namespace HawalekNow.Application.Modules.Catalog.Contracts;

public sealed class CatalogSearchProduct
{
    public Guid Id { get; set; }
    public Guid StoreId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid ActivityId { get; set; }
    public string Name { get; set; } = "";
    public string Details { get; set; } = "";
    public string? Notes { get; set; }
    public DateTimeOffset LastUpdatedAt { get; set; }
    public Guid PrimaryImageId { get; set; }
}
