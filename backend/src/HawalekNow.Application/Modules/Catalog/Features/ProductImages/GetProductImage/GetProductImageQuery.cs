using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.GetProductImage;

public sealed record GetProductImageQuery(
    Guid? ActorId,
    Guid Id,
    Guid ImageId,
    string Variant)
    : IRequest<Result<byte[]>>;
