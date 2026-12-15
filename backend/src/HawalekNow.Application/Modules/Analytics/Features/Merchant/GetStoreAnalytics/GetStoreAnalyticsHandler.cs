using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Analytics.Features.Merchant.GetStoreAnalytics;

public sealed class GetStoreAnalyticsHandler(IMerchantAnalytics service) : IRequestHandler<GetStoreAnalyticsQuery, Result<StoreAnalyticsDto>>
{
    public Task<Result<StoreAnalyticsDto>> Handle(GetStoreAnalyticsQuery request, CancellationToken cancellationToken) =>
        service.StoreAsync(request.ActorId, request.StoreId, cancellationToken);
}
