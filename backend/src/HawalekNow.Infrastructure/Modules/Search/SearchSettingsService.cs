using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Modules.Search.Validation;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchSettingsService(HawalekDbContext context, IAccountAccess identities, TimeProvider clock) : ISearchSettingsService
{
    public async Task<Result<SearchSettingsDto>> GetAsync(Guid actorId, CancellationToken cancellationToken)
    {
        if (await identities.FindAsync(actorId, cancellationToken) is not { AccountType: "Admin", EmailConfirmed: true, IsActive: true })
            return Failure(ErrorKind.Forbidden);
        var settings = await context.Set<SearchSettings>().AsNoTracking().SingleAsync(value => value.Id == SearchSettings.SingletonId, cancellationToken);
        return Result<SearchSettingsDto>.Success(ToDto(settings));
    }

    public async Task<Result<SearchSettingsDto>> UpdateAsync(Guid actorId, SearchSettingsWrite value, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || !SearchSettingsInput.Valid(value))
            return Failure(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            if (await identities.FindForMutationAsync(actorId, cancellationToken) is not { AccountType: "Admin", EmailConfirmed: true, IsActive: true })
                return Failure(ErrorKind.Forbidden);
            var settings = await context.Set<SearchSettings>().SingleAsync(item => item.Id == SearchSettings.SingletonId, cancellationToken);
            await context.Entry(settings).ReloadAsync(cancellationToken);
            if (!settings.RowVersion.AsSpan().SequenceEqual(Convert.FromBase64String(value.RowVersion)))
                return Failure(ErrorKind.Conflict);
            var previous = settings.ShowUnavailable ? "Visible" : "Hidden";
            settings.SetShowUnavailable(value.ShowUnavailable);
            context.Entry(settings).Property(item => item.ShowUnavailable).IsModified = true;
            context.Add(AuditEntry.Record(actorId, "Search.Settings.Update", "SearchSettings", settings.Id,
                value.Reason, clock.GetUtcNow(), previous, settings.ShowUnavailable ? "Visible" : "Hidden"));
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<SearchSettingsDto>.Success(ToDto(settings));
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Failure(ErrorKind.Conflict);
        }
        catch (SqlException error) when (error.Number is 1205 or 1222 or 51003)
        {
            context.ChangeTracker.Clear();
            return Failure(ErrorKind.Conflict);
        }
    }

    private static SearchSettingsDto ToDto(SearchSettings value) => new(value.ShowUnavailable, Convert.ToBase64String(value.RowVersion));
    private static Result<SearchSettingsDto> Failure(ErrorKind kind) => Result<SearchSettingsDto>.Failure(new(kind));
}
