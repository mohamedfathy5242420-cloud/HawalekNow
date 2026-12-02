using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProductImage;

public sealed record GetAdminProductImageQuery(
    Guid ActorId,
    Guid Id,
    Guid ImageId,
    string Variant)
    : IRequest<Result<byte[]>>;
