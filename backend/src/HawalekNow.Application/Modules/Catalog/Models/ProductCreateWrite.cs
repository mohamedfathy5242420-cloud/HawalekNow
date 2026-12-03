
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductCreateWrite(string Name, string Details, string? Notes = null, Guid? CategoryId = null);
