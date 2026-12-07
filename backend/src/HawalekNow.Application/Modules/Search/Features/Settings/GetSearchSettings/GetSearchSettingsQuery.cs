using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Settings.GetSearchSettings;

public sealed record GetSearchSettingsQuery(Guid ActorId) : IRequest<Result<SearchSettingsDto>>;
