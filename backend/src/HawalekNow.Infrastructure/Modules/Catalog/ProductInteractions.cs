using HawalekNow.Application.Modules.Catalog.Contracts;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductInteractions(ProductService products) : IProductInteractions
{
    public async Task<ProductInteractionInfo?> PublicAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await products.PublicAsync(id, cancellationToken);
        return result.IsSuccess ? new(result.Value.Id, result.Value.StoreId, result.Value.Name) : null;
    }
}
