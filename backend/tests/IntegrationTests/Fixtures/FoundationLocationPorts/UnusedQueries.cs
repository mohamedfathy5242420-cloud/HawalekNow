using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationLocationPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationLocationPorts;

internal sealed class UnusedQueries : ILocationQueries
{
    public Task<Result<LocationPage<LocationOption>>> OptionsAsync(LocationKind kind, Guid? governorateId, Guid? cityId, string language, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<LocationPage<LocationAdminDto>>> AdminAsync(LocationKind kind, Guid? governorateId, Guid? cityId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
}
