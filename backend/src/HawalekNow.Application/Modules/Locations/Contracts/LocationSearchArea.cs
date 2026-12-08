namespace HawalekNow.Application.Modules.Locations.Contracts;

public sealed class LocationSearchArea
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public Guid GovernorateId { get; set; }
    public string NameAr { get; set; } = "";
    public string NameEn { get; set; } = "";
}
