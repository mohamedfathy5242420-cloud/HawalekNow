using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Analytics.Features.Merchant.GetProductAnalytics;

public sealed class GetProductAnalyticsHandler(IMerchantAnalytics service) : IRequestHandler<GetProductAnalyticsQuery, Result<ProductAnalyticsPage>>
{
    public Task<Result<ProductAnalyticsPage>> Handle(GetProductAnalyticsQuery request, CancellationToken cancellationToken) =>
        service.ProductsAsync(request.ActorId, request.StoreId, request.Page, request.PageSize, cancellationToken);
}
