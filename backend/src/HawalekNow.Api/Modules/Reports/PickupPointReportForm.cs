namespace HawalekNow.Api.Modules.Reports;

public sealed class PickupPointReportForm
{
    public string Reason { get; set; } = "";
    public string? Note { get; set; }
    public IFormFile? File { get; set; }
}
