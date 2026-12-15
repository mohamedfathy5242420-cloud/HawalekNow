namespace HawalekNow.Application.Shared.Messaging;

public enum OutboxHandlingResult { Completed, Suppressed }
public interface IOutboxHandler
{
    string Kind { get; }
    Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken);
    // Replay is opt-in. A handler must revalidate its persisted business state without sending.
    Task<bool> CanRetryAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken) => Task.FromResult(false);
}
