using HawalekNow.Application.Modules.Search.Contracts;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Messaging;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchRefreshHandler(SearchProjection projection, PayloadProtection protection) : IOutboxHandler
{
    public string Kind => SearchRefreshMessage.Kind;
    public Task<bool> CanRetryAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        protection.Unprotect<SearchRefreshMessage>(Kind, protectedPayload);
        return Task.FromResult(true);
    }

    public async Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        protection.Unprotect<SearchRefreshMessage>(Kind, protectedPayload);
        await projection.RefreshAsync(cancellationToken);
        return OutboxHandlingResult.Completed;
    }
}
