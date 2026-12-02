using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadStoreAudit;

public sealed record ReadStoreAuditQuery(
    Guid ActorId,
    Guid Id,
    bool Branch = false,
    int Page = 1,
    int PageSize = 25)
    : IRequest<Result<MerchantPage<MerchantAuditDto>>>;
