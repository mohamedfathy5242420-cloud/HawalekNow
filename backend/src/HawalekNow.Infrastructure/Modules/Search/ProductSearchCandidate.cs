namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class ProductSearchCandidate
{
    public Guid ProductId { get; set; }
    public Guid ListingId { get; set; }
    public Guid StoreId { get; set; }
    public Guid BranchId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = "";
    public string StoreName { get; set; } = "";
    public string BranchName { get; set; } = "";
    public Guid AreaId { get; set; }
    public decimal Price { get; set; }
    public int Availability { get; set; }
    public DateTimeOffset LastUpdatedAt { get; set; }
    public double? DistanceMeters { get; set; }
    public int Score { get; set; }
}
