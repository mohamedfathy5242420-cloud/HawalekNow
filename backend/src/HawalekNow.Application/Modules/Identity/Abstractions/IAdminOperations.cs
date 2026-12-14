using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IAdminOperations
{
    Task<Result<AdminOperationsDto>> GetAsync(Guid actorId, CancellationToken cancellationToken);
    Task<Result<OutboxOperationalPage>> OutboxAsync(Guid actorId, string? state, int page, int pageSize, CancellationToken cancellationToken);
    Task<Result> RetryAsync(Guid actorId, Guid messageId, OutboxRetryWrite value, CancellationToken cancellationToken);
}
