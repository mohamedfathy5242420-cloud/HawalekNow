using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Analytics.Features.Merchant.GetProductAnalytics;

public sealed record GetProductAnalyticsQuery(Guid ActorId, Guid StoreId, int Page = 1, int PageSize = 20) : IRequest<Result<ProductAnalyticsPage>>;
