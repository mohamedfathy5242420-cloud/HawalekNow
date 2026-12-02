
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record AdminBranchUpdateWrite(string RowVersion, BranchWrite Details, string Reason);
