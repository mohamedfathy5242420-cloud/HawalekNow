
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ActivityWrite(string NameAr, string NameEn, bool IsActive, string? RowVersion = null);
