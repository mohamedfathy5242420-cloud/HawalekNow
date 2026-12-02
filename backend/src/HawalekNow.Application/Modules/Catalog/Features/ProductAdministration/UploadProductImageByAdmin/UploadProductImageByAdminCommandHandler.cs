using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UploadProductImageByAdmin;

public sealed class UploadProductImageByAdminCommandHandler(IProductAdministration service)
    : IRequestHandler<UploadProductImageByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(
        UploadProductImageByAdminCommand request,
        CancellationToken cancellationToken) =>
        service.UploadImageAsync(
            request.ActorId,
            request.Id,
            request.RowVersion,
            request.Input,
            request.Reason,
            cancellationToken);
}
