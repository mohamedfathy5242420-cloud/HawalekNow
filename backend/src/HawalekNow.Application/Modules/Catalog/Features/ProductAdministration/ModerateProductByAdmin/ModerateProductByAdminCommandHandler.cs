using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.ModerateProductByAdmin;

public sealed class ModerateProductByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<ModerateProductByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        ModerateProductByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.ModerateAsync(
            request.ActorId,
            request.Id,
            request.Action,
            request.Value,
            cancellationToken);
}
