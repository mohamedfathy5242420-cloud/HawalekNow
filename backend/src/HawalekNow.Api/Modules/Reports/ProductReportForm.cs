namespace HawalekNow.Api.Modules.Reports;

public sealed class ProductReportForm
{
    public string Reason { get; set; } = "";
    public string? Note { get; set; }
    public IFormFile? File { get; set; }
}
