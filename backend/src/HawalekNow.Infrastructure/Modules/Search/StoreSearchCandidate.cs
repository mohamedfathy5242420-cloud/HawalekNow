namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class StoreSearchCandidate
{
    public Guid StoreId { get; set; }
    public string Name { get; set; } = "";
    public int BranchCount { get; set; }
    public double? DistanceMeters { get; set; }
    public int Score { get; set; }
}
