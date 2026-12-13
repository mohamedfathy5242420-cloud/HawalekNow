using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Favorites.Models;

namespace HawalekNow.Application.Modules.Favorites.Features.Stores.SetStoreFavorite;

public sealed record SetStoreFavoriteCommand(Guid ActorId, Guid TargetId, bool Saved) : IRequest<Result>;
