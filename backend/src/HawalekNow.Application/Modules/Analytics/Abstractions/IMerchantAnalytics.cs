using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Analytics.Abstractions;

public interface IMerchantAnalytics
{
    Task<Result<StoreAnalyticsDto>> StoreAsync(Guid actorId, Guid storeId, CancellationToken cancellationToken);
    Task<Result<ProductAnalyticsPage>> ProductsAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken);
}
