
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record CategoryWrite(
    Guid ActivityId,
    Guid? ParentId,
    string NameAr,
    string NameEn,
    bool IsActive,
    string? RowVersion = null);
