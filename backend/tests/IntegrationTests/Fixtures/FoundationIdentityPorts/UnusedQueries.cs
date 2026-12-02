using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts;

internal sealed class UnusedQueries : IIdentityAccountQueries
{
    public Task<CustomerIdentityInfo?> CustomerIdentityAsync(Guid userId, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
    public Task<IReadOnlyList<AccountSessionInfo>> SessionsAsync(Guid userId, Guid currentSessionId, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
    public Task<AccountSessionInfo?> SessionAsync(Guid userId, Guid sessionId, Guid currentSessionId, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
}
