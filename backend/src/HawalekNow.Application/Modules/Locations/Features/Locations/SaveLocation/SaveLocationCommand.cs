using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.SaveLocation;

public sealed record SaveLocationCommand(
    LocationKind Kind,
    Guid? Id,
    LocationWrite Value)
    : IRequest<Result<LocationAdminDto>>;
