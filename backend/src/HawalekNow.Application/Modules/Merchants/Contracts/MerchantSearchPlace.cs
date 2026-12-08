namespace HawalekNow.Application.Modules.Merchants.Contracts;

public sealed class MerchantSearchPlace
{
    public Guid StoreId { get; set; }
    public Guid OwnerUserId { get; set; }
    public Guid ActivityId { get; set; }
    public string StoreName { get; set; } = "";
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = "";
    public Guid AreaId { get; set; }
    public Guid CityId { get; set; }
    public Guid GovernorateId { get; set; }
    public double? DistanceMeters { get; set; }
}
