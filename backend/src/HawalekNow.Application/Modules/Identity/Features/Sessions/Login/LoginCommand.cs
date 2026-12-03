using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Sessions.Login;

public sealed record LoginCommand(
    string AccountType,
    string Identifier,
    string Password)
    : IRequest<Result<SessionCredentials>>;
