using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Locations.Abstractions;

public interface ILocationAdministration
{
    Task<Result<LocationAdminDto>> SaveAsync(
        LocationKind kind,
        Guid? id,
        LocationWrite value,
        CancellationToken cancellationToken);
    Task<Result> DeleteAsync(LocationKind kind, Guid id, string rowVersion, CancellationToken cancellationToken);
}
