using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetProductAudit;

public sealed record GetProductAuditQuery(
    Guid ActorId,
    Guid Id,
    int Page,
    int PageSize)
    : IRequest<Result<CatalogPage<ProductAuditDto>>>;
