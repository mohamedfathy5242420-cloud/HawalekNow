namespace HawalekNow.Application.Modules.Catalog.Contracts;

// Called before Merchants cascades stores inside Identity's existing outer purge transaction.
// Catalog retains ownership of product queries, image references and deletion intents; no entity crosses modules.
public interface IProductAccountFiles
{
    Task<int> QueueBeforeStorePurgeInsideTransactionAsync(Guid ownerId, IReadOnlyCollection<Guid> storeIds, CancellationToken cancellationToken);
}
