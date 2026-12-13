namespace HawalekNow.Infrastructure.Shared.Messaging;

public sealed record OutgoingEmail(string Recipient, string Subject, string Text, Guid MessageId);
