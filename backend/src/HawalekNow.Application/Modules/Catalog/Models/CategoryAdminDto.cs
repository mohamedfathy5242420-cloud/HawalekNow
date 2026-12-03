
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record CategoryAdminDto(
    Guid Id,
    Guid ActivityId,
    Guid? ParentId,
    string NameAr,
    string NameEn,
    bool IsActive,
    string RowVersion);
