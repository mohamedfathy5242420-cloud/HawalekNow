using Hangfire;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class DeletionScheduleHandler(
    HawalekDbContext context,
    IdentityStateLock stateLock,
    PayloadProtection protection,
    IBackgroundJobClient jobs)
    : IOutboxHandler
{
    public const string MessageKind = "identity.deletion-schedule.v1";
    public string Kind => MessageKind;

    public async Task<OutboxHandlingResult> HandleAsync(
        Guid messageId,
        string protectedPayload,
        CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<DeletionSchedulePayload>(Kind, protectedPayload);
        await using var transaction = await context.BeginAsync(cancellationToken);
        await stateLock.AcquireAsync(payload.UserId, cancellationToken);
        var deletion = await context.Set<AccountDeletion>().SingleOrDefaultAsync(
            value => value.UserId == payload.UserId,
            cancellationToken);
        if (deletion is null || deletion.Generation != payload.Generation || deletion.RestoredAt is not null || !await context.Set<ApplicationUser>().AnyAsync(
            value => value.Id == payload.UserId
            && value.AccountType != AccountType.Admin
            && value.AccessStatus == AccountAccessStatus.Deleted,
            cancellationToken))
            return OutboxHandlingResult.Suppressed;
        if (deletion.ScheduledJobId is null)
        {
            // Hangfire commits separately. Lost acknowledgement can duplicate a job; the purge guard is authoritative.
            var jobId = jobs.Schedule<AccountPurgeJob>(
                job => job.RunAsync(
                    payload.UserId,
                    payload.Generation,
                    CancellationToken.None),
                deletion.PurgeAt);
            deletion.RecordSchedule(jobId);
            await context.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return OutboxHandlingResult.Completed;
    }
}
