using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Modules.Reports.Contracts;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Operations;
using HawalekNow.Application.Shared.Operations.Validation;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class AdminOperations(HawalekDbContext context, IAccountAccess accounts, IReportOperations reports,
    IOutboxOperations outbox, IJobOperations jobs, IOutboxRecovery recovery, TimeProvider clock) : IAdminOperations
{
    public async Task<Result<AdminOperationsDto>> GetAsync(Guid actorId, CancellationToken cancellationToken)
    {
        await using var transaction = await context.BeginAsync(cancellationToken);
        if (!await AdminAsync(actorId, cancellationToken))
            return Result<AdminOperationsDto>.Failure(new(ErrorKind.Forbidden));
        var rows = await context.Set<ApplicationUser>().AsNoTracking()
            .GroupBy(value => new { value.AccountType, value.AccessStatus, value.EmailConfirmed })
            .Select(group => new { group.Key.AccountType, group.Key.AccessStatus, group.Key.EmailConfirmed, Count = group.LongCount() })
            .ToArrayAsync(cancellationToken);
        var accountCounts = rows.OrderBy(value => value.AccountType).ThenBy(value => value.AccessStatus).ThenBy(value => value.EmailConfirmed)
            .Select(value => new AccountOperationalCount(value.AccountType.ToString(), value.AccessStatus.ToString(), value.EmailConfirmed, value.Count)).ToArray();
        var result = new AdminOperationsDto(accountCounts, await reports.CountsAsync(cancellationToken),
            await outbox.CountsAsync(cancellationToken), await jobs.CountsAsync(cancellationToken), clock.GetUtcNow());
        await transaction.CommitAsync(cancellationToken);
        return Result<AdminOperationsDto>.Success(result);
    }

    public async Task<Result<OutboxOperationalPage>> OutboxAsync(Guid actorId, string? state, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (!OperationalInput.State(state) || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            return Result<OutboxOperationalPage>.Failure(new(ErrorKind.Validation));
        await using var transaction = await context.BeginAsync(cancellationToken);
        if (!await AdminAsync(actorId, cancellationToken))
            return Result<OutboxOperationalPage>.Failure(new(ErrorKind.Forbidden));
        var result = await outbox.PageAsync(state, page, pageSize, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result<OutboxOperationalPage>.Success(result);
    }

    public async Task<Result> RetryAsync(Guid actorId, Guid messageId, OutboxRetryWrite value, CancellationToken cancellationToken)
    {
        if (value is null)
            return Result.Failure(new(ErrorKind.Validation));
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            if (!await AdminAsync(actorId, cancellationToken))
                return Result.Failure(new(ErrorKind.Forbidden));
            var result = await recovery.RetryInsideTransactionAsync(actorId, messageId, value.RowVersion, value.Reason, cancellationToken);
            if (!result.IsSuccess)
                return result;
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
        catch (SqlException error) when (error.Number is 1205 or 1222)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
    }

    private async Task<bool> AdminAsync(Guid actorId, CancellationToken cancellationToken) => actorId != Guid.Empty &&
        await accounts.FindForMutationAsync(actorId, cancellationToken) is { AccountType: "Admin", EmailConfirmed: true, IsActive: true };
}
