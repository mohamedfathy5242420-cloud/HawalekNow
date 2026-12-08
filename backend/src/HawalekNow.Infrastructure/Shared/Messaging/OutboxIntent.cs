namespace HawalekNow.Infrastructure.Shared.Messaging;

public sealed record OutboxIntent(string Kind, object Payload);
