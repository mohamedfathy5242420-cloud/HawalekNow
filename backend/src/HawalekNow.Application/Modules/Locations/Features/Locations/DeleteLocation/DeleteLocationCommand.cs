using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.DeleteLocation;

public sealed record DeleteLocationCommand(LocationKind Kind, Guid Id, string RowVersion) : IRequest<Result>;
