namespace HawalekNow.Application.Modules.Catalog.Contracts;

public interface IProductInteractions
{
    Task<ProductInteractionInfo?> PublicAsync(Guid id, CancellationToken cancellationToken);
}
