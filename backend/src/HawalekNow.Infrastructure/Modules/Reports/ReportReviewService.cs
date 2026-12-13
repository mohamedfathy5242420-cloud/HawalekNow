using System.Collections.Immutable;
using HawalekNow.Application.Modules.Notifications.Contracts;
using HawalekNow.Application.Modules.Reports.Features.Review.ReportValidated;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Reports;

public sealed class ReportReviewService(HawalekDbContext context, IAccountAccess accounts, IFileStorage files, TimeProvider clock, IValidatedReportNotifications notifications) : IReportReviewService
{
    public async Task<Result<ReportPage>> ListAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            return Fail<ReportPage>(ErrorKind.Validation);
        if (!await AdminAsync(actorId, false, cancellationToken))
            return Fail<ReportPage>(ErrorKind.Forbidden);
        var rows = await context.Set<Report>().AsNoTracking().OrderBy(value => value.CreatedAt).ThenBy(value => value.Id)
            .Skip((page - 1) * pageSize).Take(pageSize + 1).ToListAsync(cancellationToken);
        return Result<ReportPage>.Success(new(rows.Take(pageSize).Select(Dto).ToImmutableArray(), page, pageSize, rows.Count > pageSize));
    }

    public async Task<Result<AdminReportDto>> GetAsync(Guid actorId, Guid id, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty)
            return Fail<AdminReportDto>(ErrorKind.Validation);
        if (!await AdminAsync(actorId, false, cancellationToken))
            return Fail<AdminReportDto>(ErrorKind.Forbidden);
        var report = await context.Set<Report>().AsNoTracking().SingleOrDefaultAsync(value => value.Id == id, cancellationToken);
        return report is null ? Fail<AdminReportDto>(ErrorKind.NotFound) : Result<AdminReportDto>.Success(Dto(report));
    }

    public async Task<Result<byte[]>> AttachmentAsync(Guid actorId, Guid id, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty)
            return Fail<byte[]>(ErrorKind.Validation);
        if (!await AdminAsync(actorId, false, cancellationToken))
            return Fail<byte[]>(ErrorKind.Forbidden);
        var key = await context.Set<Report>().AsNoTracking().Where(value => value.Id == id).Select(value => value.ImageKey)
            .SingleOrDefaultAsync(cancellationToken);
        if (key is null)
            return Fail<byte[]>(ErrorKind.NotFound);
        try
        {
            var bytes = await files.ReadImageAsync(key, cancellationToken);
            return bytes is null ? Fail<byte[]>(ErrorKind.Unavailable) : Result<byte[]>.Success(bytes);
        }
        catch (IOException) { return Fail<byte[]>(ErrorKind.Unavailable); }
        catch (UnauthorizedAccessException) { return Fail<byte[]>(ErrorKind.Unavailable); }
    }

    public async Task<Result<AdminReportDto>> ReviewAsync(Guid actorId, Guid id, string status, string rowVersion,
        string reason, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || !ReportReviewInput.State(status) ||
            !ReportReviewInput.Version(rowVersion) || !ReportReasonRules.Review(reason))
            return Fail<AdminReportDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            if (!await AdminAsync(actorId, true, cancellationToken))
                return Fail<AdminReportDto>(ErrorKind.Forbidden);
            var report = await context.Set<Report>().SingleOrDefaultAsync(value => value.Id == id, cancellationToken);
            if (report is null)
                return Fail<AdminReportDto>(ErrorKind.NotFound);
            await context.Entry(report).ReloadAsync(cancellationToken);
            if (!report.RowVersion.AsSpan().SequenceEqual(Convert.FromBase64String(rowVersion)))
                return Fail<AdminReportDto>(ErrorKind.Conflict);
            var previous = report.Status;
            var next = Enum.Parse<ReportStatus>(status);
            var now = clock.GetUtcNow();
            if (!report.TryReview(next, actorId, reason, now))
                return Fail<AdminReportDto>(ErrorKind.Conflict);
            if (report.ValidatedEvent is { } validated)
                await new ReportValidatedHandler(notifications).HandleAsync(validated, cancellationToken);
            context.Add(AuditEntry.Record(actorId, "Report.Review", "Report", id, reason, now, previous.ToString(), next.ToString()));
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            report.AcceptEvents();
            return Result<AdminReportDto>.Success(Dto(report));
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Fail<AdminReportDto>(ErrorKind.Conflict);
        }
        catch (SqlException error) when (error.Number is 1205 or 1222 or 51003 or 51031)
        {
            context.ChangeTracker.Clear();
            return Fail<AdminReportDto>(ErrorKind.Conflict);
        }
    }

    private async Task<bool> AdminAsync(Guid actorId, bool mutation, CancellationToken cancellationToken) =>
        (mutation ? await accounts.FindForMutationAsync(actorId, cancellationToken) : await accounts.FindAsync(actorId, cancellationToken))
            is { AccountType: "Admin", EmailConfirmed: true, IsActive: true };
    internal static AdminReportDto Dto(Report value) => new(value.Id, value.Kind.ToString(), value.TargetId, value.StoreId,
        value.Reason, value.Note, value.Status.ToString(), value.CreatedAt, value.ImageKey is not null, Convert.ToBase64String(value.RowVersion));
    private static Result<T> Fail<T>(ErrorKind kind) => Result<T>.Failure(new(kind));
}
