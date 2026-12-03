
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record ActivityChangeWrite(Guid ActivityId, string StoreRowVersion, string? Reason = null);
