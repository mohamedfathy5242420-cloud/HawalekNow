namespace HawalekNow.Application.Modules.Catalog.Contracts;

public sealed class CatalogSearchListing
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid StoreId { get; set; }
    public Guid BranchId { get; set; }
    public decimal Price { get; set; }
    public int Availability { get; set; }
    public DateTimeOffset LastUpdatedAt { get; set; }
}
