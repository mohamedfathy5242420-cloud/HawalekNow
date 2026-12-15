using HawalekNow.Application.Shared.Operations.Models;

namespace HawalekNow.Application.Shared.Operations;

public interface IOutboxOperations
{
    Task<IReadOnlyDictionary<string, long>> CountsAsync(CancellationToken cancellationToken);
    Task<OutboxOperationalPage> PageAsync(string? state, int page, int pageSize, CancellationToken cancellationToken);
}
