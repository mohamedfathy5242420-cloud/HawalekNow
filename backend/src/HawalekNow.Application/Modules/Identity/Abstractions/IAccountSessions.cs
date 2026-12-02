using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IAccountSessions
{
    Task<Result<SessionCredentials>> LoginAsync(
        string accountType,
        string identifier,
        string password,
        CancellationToken cancellationToken);
    Task<Result<SessionCredentials>> RefreshAsync(string? credential, CancellationToken cancellationToken);
    Task<SessionActor?> FindActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
}
