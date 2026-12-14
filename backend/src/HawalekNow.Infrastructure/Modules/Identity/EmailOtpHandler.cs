using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class EmailOtpHandler(
    HawalekDbContext context,
    PayloadProtection protection,
    IIdentityEmailTransport transport,
    TimeProvider clock)
    : IOutboxHandler
{
    public const string MessageKind = "identity.email-otp.v1";
    public string Kind => MessageKind;

    public async Task<OutboxHandlingResult> HandleAsync(
        Guid messageId,
        string protectedPayload,
        CancellationToken cancellationToken)
    {
        if (!await CanRetryAsync(messageId, protectedPayload, cancellationToken))
            return OutboxHandlingResult.Suppressed;
        var payload = protection.Unprotect<EmailOtpPayload>(Kind, protectedPayload);
        await transport.SendAsync(
            new(payload.Email, "HawalekNow verification code",
                $"Purpose: {payload.Purpose}\nCode: {payload.Code}\nExpires in ten minutes.\n", messageId), cancellationToken);
        return OutboxHandlingResult.Completed;
    }

    public async Task<bool> CanRetryAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<EmailOtpPayload>(Kind, protectedPayload);
        var now = clock.GetUtcNow();
        var valid = await context.Set<OtpChallenge>().AsNoTracking().AnyAsync(
            value => value.UserId == payload.UserId
            && value.Purpose == payload.Purpose
            && value.Generation == payload.Generation
            && value.ConsumedAt == null
            && (value.LockedUntil == null || value.LockedUntil <= now)
            && value.ExpiresAt > now,
            cancellationToken);
        var recovery = payload.Purpose == OtpPurpose.AccountRecovery;
        if (recovery
            && !await context.Set<AccountDeletion>().AnyAsync(
            value => value.UserId == payload.UserId
            && value.RestoredAt == null
            && value.PurgeAt > now,
            cancellationToken))
            return false;
        if (!valid || !await context.Set<ApplicationUser>().AnyAsync(
            value => value.Id == payload.UserId
            && (recovery ? value.AccessStatus == AccountAccessStatus.Deleted
            && value.AccountType != AccountType.Admin : value.AccessStatus == AccountAccessStatus.Active),
            cancellationToken))
            return false;
        return true;
    }
}
