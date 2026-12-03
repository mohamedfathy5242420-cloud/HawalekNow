using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationLocationPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationLocationPorts;

internal sealed class UnusedAdministration : ILocationAdministration
{
    public Task<Result<LocationAdminDto>> SaveAsync(LocationKind kind, Guid? id, LocationWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result> DeleteAsync(LocationKind kind, Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
}
