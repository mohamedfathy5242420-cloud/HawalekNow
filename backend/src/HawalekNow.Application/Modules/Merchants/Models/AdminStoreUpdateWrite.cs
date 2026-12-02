
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record AdminStoreUpdateWrite(string RowVersion, StoreWrite Details, string Reason);
