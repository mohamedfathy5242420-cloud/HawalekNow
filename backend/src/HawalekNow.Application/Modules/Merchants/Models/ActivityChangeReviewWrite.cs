
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record ActivityChangeReviewWrite(string RowVersion, string StoreRowVersion, string? Reason = null);
