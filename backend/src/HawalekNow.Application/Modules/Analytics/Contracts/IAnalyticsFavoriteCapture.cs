namespace HawalekNow.Application.Modules.Analytics.Contracts;

public interface IAnalyticsFavoriteCapture
{
    // Only an actual new favorite in the caller's transaction may invoke this contract.
    Task SaveInsideTransactionAsync(Guid actorId, Guid targetId, string targetKind, Guid storeId, CancellationToken cancellationToken);
}
