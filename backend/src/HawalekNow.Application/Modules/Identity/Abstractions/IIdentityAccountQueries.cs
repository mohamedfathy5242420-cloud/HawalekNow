using HawalekNow.Application.Modules.Identity.Models;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IIdentityAccountQueries
{
    Task<CustomerIdentityInfo?> CustomerIdentityAsync(Guid userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<AccountSessionInfo>> SessionsAsync(
        Guid userId,
        Guid currentSessionId,
        CancellationToken cancellationToken);
    Task<AccountSessionInfo?> SessionAsync(
        Guid userId,
        Guid sessionId,
        Guid currentSessionId,
        CancellationToken cancellationToken);
}
