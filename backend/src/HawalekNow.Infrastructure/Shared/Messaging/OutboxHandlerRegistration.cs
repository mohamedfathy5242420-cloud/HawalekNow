using HawalekNow.Application.Shared.Messaging;

namespace HawalekNow.Infrastructure.Shared.Messaging;

// Metadata can be read without constructing a handler or its external-service dependencies.
public sealed record OutboxHandlerRegistration(string Kind, Func<IServiceProvider, IOutboxHandler> Resolve, bool SupportsRecovery = false);
