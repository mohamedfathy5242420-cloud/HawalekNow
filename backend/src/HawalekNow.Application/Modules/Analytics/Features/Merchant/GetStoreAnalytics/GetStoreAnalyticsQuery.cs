using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Analytics.Features.Merchant.GetStoreAnalytics;

public sealed record GetStoreAnalyticsQuery(Guid ActorId, Guid StoreId) : IRequest<Result<StoreAnalyticsDto>>;
