using HawalekNow.Application.Modules.Notifications.Models;

namespace HawalekNow.Application.Modules.Notifications.Abstractions;

public interface INotificationEmailTransport
{
    Task SendAsync(NotificationEmail email, CancellationToken cancellationToken);
}
