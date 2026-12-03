
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductUpdateWrite(
    string RowVersion,
    string Name,
    string Details,
    string? Notes = null,
    Guid? CategoryId = null);
