using HawalekNow.Infrastructure.Shared.Messaging;
using System.Net.Mail;
using HawalekNow.Domain.Modules.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed record IdentityEmail(string Recipient, string Subject, string Text, Guid MessageId);
public interface IIdentityEmailTransport
{
    Task SendAsync(IdentityEmail email, CancellationToken cancellationToken);
}

public sealed class MailpitEmailTransport(IConfiguration configuration, IHostEnvironment environment) : IIdentityEmailTransport
{
    public Task SendAsync(IdentityEmail email, CancellationToken cancellationToken) =>
        new DevelopmentSmtpTransport(configuration, environment).SendAsync(
            new(email.Recipient, email.Subject, email.Text, email.MessageId), cancellationToken);
}

public sealed record EmailOtpPayload(Guid UserId, OtpPurpose Purpose, Guid Generation, string Email, string Code);
