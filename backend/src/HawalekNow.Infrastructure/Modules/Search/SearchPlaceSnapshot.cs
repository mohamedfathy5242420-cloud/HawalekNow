namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchPlaceSnapshot
{
    public Guid StoreId { get; set; }
    public Guid ActivityId { get; set; }
    public string StoreName { get; set; } = "";
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = "";
    public Guid AreaId { get; set; }
    public double? DistanceMeters { get; set; }
}
