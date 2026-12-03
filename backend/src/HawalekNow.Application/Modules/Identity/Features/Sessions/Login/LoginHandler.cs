using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Sessions.Login;

public sealed class LoginHandler(IAccountSessions service) : IRequestHandler<LoginCommand, Result<SessionCredentials>>
{
    public Task<Result<SessionCredentials>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken) =>
        service.LoginAsync(
            request.AccountType,
            request.Identifier,
            request.Password,
            cancellationToken);
}
