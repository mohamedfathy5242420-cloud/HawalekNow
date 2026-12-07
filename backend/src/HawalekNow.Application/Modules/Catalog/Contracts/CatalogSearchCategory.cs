namespace HawalekNow.Application.Modules.Catalog.Contracts;

public sealed record CatalogSearchCategory(Guid Id, Guid ActivityId, Guid? ParentId, string NameAr, string NameEn, string ReferenceText, bool Eligible, IReadOnlyList<Guid> AncestorIds);
