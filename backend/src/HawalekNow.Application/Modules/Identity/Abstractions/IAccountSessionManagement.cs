using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IAccountSessionManagement
{
    Task<Result> LogoutAsync(string? refreshCredential, CancellationToken cancellationToken);
    Task<Result> LogoutAllAsync(Guid userId, CancellationToken cancellationToken);
    Task<Result> RevokeAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
}
