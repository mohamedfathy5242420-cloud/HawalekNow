using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Sessions.RefreshSession;

public sealed record RefreshSessionCommand(string? Credential) : IRequest<Result<SessionCredentials>>;
