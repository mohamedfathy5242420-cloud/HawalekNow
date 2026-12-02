using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Locations.Abstractions;

public interface ILocationQueries
{
    Task<Result<LocationPage<LocationOption>>> OptionsAsync(
        LocationKind kind,
        Guid? governorateId,
        Guid? cityId,
        string language,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<LocationPage<LocationAdminDto>>> AdminAsync(
        LocationKind kind,
        Guid? governorateId,
        Guid? cityId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
