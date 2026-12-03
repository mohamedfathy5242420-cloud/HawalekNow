namespace HawalekNow.Application.Modules.Catalog.Contracts;

public interface IProductActivityChanges
{
    // Joins the caller's transaction; stages Catalog changes and Audit without SaveChanges/Commit.
    Task<int> DraftIncompatibleInsideTransactionAsync(Guid storeId, Guid activityId, Guid actorId, string? reason, DateTimeOffset now, CancellationToken cancellationToken);
}
