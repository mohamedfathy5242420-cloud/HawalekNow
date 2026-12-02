using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts;

internal sealed class UnusedSessions : IAccountSessions
{
    public Task<Result<SessionCredentials>> LoginAsync(string accountType, string identifier, string password, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
    public Task<Result<SessionCredentials>> RefreshAsync(string? credential, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
    public Task<SessionActor?> FindActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
}
