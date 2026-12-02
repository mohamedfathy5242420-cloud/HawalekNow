using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.UploadProductImage;

public sealed record UploadProductImageCommand(
    Guid ActorId,
    Guid Id,
    string RowVersion,
    Stream Input)
    : IRequest<Result<ProductDto>>;
