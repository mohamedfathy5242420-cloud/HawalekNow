using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Settings.UpdateSearchSettings;

public sealed record UpdateSearchSettingsCommand(Guid ActorId, SearchSettingsWrite Value) : IRequest<Result<SearchSettingsDto>>;
