namespace HawalekNow.Application.Modules.Notifications.Models;

public sealed record NotificationEmail(string Recipient, string Subject, string Text, Guid MessageId);
