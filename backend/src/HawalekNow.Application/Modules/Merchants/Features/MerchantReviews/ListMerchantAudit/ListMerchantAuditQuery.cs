using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ListMerchantAudit;

public sealed record ListMerchantAuditQuery(
    Guid ActorId,
    Guid Id,
    int Page = 1,
    int PageSize = 25)
    : IRequest<Result<MerchantPage<MerchantAuditDto>>>;
