using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Shared.Messaging;

public interface IOutboxRecovery
{
    // The authorized caller owns the SQL transaction and commits both the retry and its audit.
    Task<Result> RetryInsideTransactionAsync(Guid actorId, Guid messageId, string rowVersion, string reason, CancellationToken cancellationToken);
}
