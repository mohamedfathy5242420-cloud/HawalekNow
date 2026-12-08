using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationSearchPorts;

internal sealed class UnusedSettings : ISearchSettingsService
{
    public Task<Result<SearchSettingsDto>> GetAsync(Guid actorId, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<Result<SearchSettingsDto>> UpdateAsync(Guid actorId, SearchSettingsWrite value, CancellationToken cancellationToken) => throw new NotSupportedException();
}
