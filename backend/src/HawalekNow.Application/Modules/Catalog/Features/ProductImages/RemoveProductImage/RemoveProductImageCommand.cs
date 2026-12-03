using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.RemoveProductImage;

public sealed record RemoveProductImageCommand(
    Guid ActorId,
    Guid Id,
    Guid ImageId,
    string RowVersion)
    : IRequest<Result<ProductDto>>;
