using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.Logout;

public sealed class LogoutHandler(IAccountSessionManagement service) : IRequestHandler<LogoutCommand, Result>
{
    public Task<Result> Handle(
        LogoutCommand request,
        CancellationToken cancellationToken) =>
        service.LogoutAsync(
            request.RefreshCredential,
            cancellationToken);
}
