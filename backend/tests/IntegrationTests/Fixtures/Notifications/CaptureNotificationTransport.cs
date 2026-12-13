using System.Collections.Concurrent;
using HawalekNow.Application.Modules.Notifications.Abstractions;
using HawalekNow.Application.Modules.Notifications.Models;

namespace HawalekNow.IntegrationTests.Fixtures.Notifications;

public sealed class CaptureNotificationTransport(int failures = 0) : INotificationEmailTransport
{
    private int remaining = failures;
    private int attempts;
    public int Attempts => attempts;
    public ConcurrentQueue<NotificationEmail> Accepted { get; } = new();
    public Task SendAsync(NotificationEmail email, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref attempts);
        if (Interlocked.Decrement(ref remaining) >= 0)
            throw new InvalidOperationException("Injected failure before SMTP acceptance.");
        Accepted.Enqueue(email);
        return Task.CompletedTask;
    }
}
