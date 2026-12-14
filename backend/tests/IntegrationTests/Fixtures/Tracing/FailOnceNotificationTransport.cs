using HawalekNow.Application.Modules.Notifications.Abstractions;
using HawalekNow.Application.Modules.Notifications.Models;

namespace HawalekNow.IntegrationTests.Fixtures.Tracing;

public sealed class FailOnceNotificationTransport(INotificationEmailTransport inner, TraceAttempts attempts) : INotificationEmailTransport
{
    public Task SendAsync(NotificationEmail email, CancellationToken cancellationToken)
    {
        if (attempts.FailFirst())
            throw new InvalidOperationException("private-mail-transport-exception-sentinel");
        return inner.SendAsync(email, cancellationToken);
    }
}
