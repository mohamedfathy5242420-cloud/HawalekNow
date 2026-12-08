using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Search.Abstractions;

public interface ISearchSettingsService
{
    Task<Result<SearchSettingsDto>> GetAsync(Guid actorId, CancellationToken cancellationToken);
    Task<Result<SearchSettingsDto>> UpdateAsync(Guid actorId, SearchSettingsWrite value, CancellationToken cancellationToken);
}
