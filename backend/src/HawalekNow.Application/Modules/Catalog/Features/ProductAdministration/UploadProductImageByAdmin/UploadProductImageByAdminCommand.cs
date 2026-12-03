using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UploadProductImageByAdmin;

public sealed record UploadProductImageByAdminCommand(
    Guid ActorId,
    Guid Id,
    string RowVersion,
    Stream Input,
    string Reason)
    : IRequest<Result<ProductDto>>;
