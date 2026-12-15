using HawalekNow.Application.Modules.Notifications.Abstractions;
using HawalekNow.Application.Modules.Notifications.Contracts;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Notifications;

public static class NotificationRegistration
{
    public static IServiceCollection AddReportNotifications(this IServiceCollection services) => services.AddOutboxPersistence()
        .AddScoped<IValidatedReportNotifications, ValidatedReportNotifications>()
        .AddScoped<ReportNotificationLock>()
        .AddScoped<INotificationEmailTransport, NotificationEmailTransport>()
        .AddOutboxHandler<ValidatedReportHandler>(ValidatedReportHandler.MessageKind, supportsRecovery: true);
}
