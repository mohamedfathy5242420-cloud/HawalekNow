using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts;

internal sealed class UnusedAdminOperations : IAdminOperations
{
    public Task<Result<AdminOperationsDto>> GetAsync(Guid actorId, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<OutboxOperationalPage>> OutboxAsync(Guid actorId, string? state, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result> RetryAsync(Guid actorId, Guid messageId, OutboxRetryWrite value, CancellationToken cancellationToken) => throw Unused();
    private static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
