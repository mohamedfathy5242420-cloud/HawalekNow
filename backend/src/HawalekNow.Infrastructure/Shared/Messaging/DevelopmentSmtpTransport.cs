using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace HawalekNow.Infrastructure.Shared.Messaging;

public sealed class DevelopmentSmtpTransport(IConfiguration configuration, IHostEnvironment environment)
{
    public async Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
            throw new InvalidOperationException("Mailpit transport is restricted to Development.");
        var host = configuration["Email:SmtpHost"] ?? "127.0.0.1";
        if (host is not "127.0.0.1" and not "localhost" and not "::1")
            throw new InvalidOperationException("Development SMTP must use loopback.");
        var port = configuration.GetValue<int>("Email:SmtpPort");
        if (port is < 1 or > 65535)
            throw new InvalidOperationException("Configure the local Mailpit SMTP port.");
        using var message = new MailMessage("no-reply@hawaleknow.invalid", email.Recipient, email.Subject, email.Text);
        message.Headers.Add("X-HawalekNow-Message-ID", email.MessageId.ToString("N"));
        using var smtp = new SmtpClient(host, port)
        {
            EnableSsl = false,
            DeliveryFormat = SmtpDeliveryFormat.International
        };
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        try
        {
            await smtp.SendMailAsync(message, timeout.Token);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            throw new InvalidOperationException("Email delivery failed.");
        }
    }
}
