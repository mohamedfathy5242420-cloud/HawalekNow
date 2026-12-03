using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetProductAudit;

public sealed class GetProductAuditQueryHandler(IProductAdministration service)
    : IRequestHandler<GetProductAuditQuery, Result<CatalogPage<ProductAuditDto>>>
{
    public Task<Result<CatalogPage<ProductAuditDto>>> Handle(
        GetProductAuditQuery request,
        CancellationToken cancellationToken) =>
        service.AuditAsync(
            request.ActorId,
            request.Id,
            request.Page,
            request.PageSize,
            cancellationToken);
}
