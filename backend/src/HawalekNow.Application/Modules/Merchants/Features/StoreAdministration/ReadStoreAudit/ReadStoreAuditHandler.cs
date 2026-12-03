using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadStoreAudit;

public sealed class ReadStoreAuditHandler(IStoreAdministration service)
    : IRequestHandler<ReadStoreAuditQuery, Result<MerchantPage<MerchantAuditDto>>>
{
    public Task<Result<MerchantPage<MerchantAuditDto>>> Handle(
        ReadStoreAuditQuery request,
        CancellationToken cancellationToken) =>
        service.AuditAsync(
            request.ActorId,
            request.Id,
            request.Branch,
            request.Page,
            request.PageSize,
            cancellationToken);
}
