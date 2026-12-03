using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Search.Abstractions;

public interface ISynonymAdministration
{
    Task<Result<SynonymDto>> SaveAsync(Guid? id, SynonymWrite value, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(Guid id, string rowVersion, CancellationToken cancellationToken);
    Task<Result<SynonymPage>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);
}
