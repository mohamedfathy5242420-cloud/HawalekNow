using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Favorites.Models;

namespace HawalekNow.Application.Modules.Favorites.Features.Products.SetProductFavorite;

public sealed record SetProductFavoriteCommand(Guid ActorId, Guid TargetId, bool Saved) : IRequest<Result>;
