using HawalekNow.Application.Modules.Notifications.Abstractions;
using HawalekNow.Application.Modules.Notifications.Models;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace HawalekNow.Infrastructure.Modules.Notifications;

public sealed class NotificationEmailTransport(IConfiguration configuration, IHostEnvironment environment) : INotificationEmailTransport
{
    public Task SendAsync(NotificationEmail email, CancellationToken cancellationToken) =>
        new DevelopmentSmtpTransport(configuration, environment).SendAsync(
            new(email.Recipient, email.Subject, email.Text, email.MessageId), cancellationToken);
}
