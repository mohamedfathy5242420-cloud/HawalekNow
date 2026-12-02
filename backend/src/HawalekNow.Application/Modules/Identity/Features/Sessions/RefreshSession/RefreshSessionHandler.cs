using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Sessions.RefreshSession;

public sealed class RefreshSessionHandler(IAccountSessions service)
    : IRequestHandler<RefreshSessionCommand, Result<SessionCredentials>>
{
    public Task<Result<SessionCredentials>> Handle(
        RefreshSessionCommand request,
        CancellationToken cancellationToken) =>
        service.RefreshAsync(
            request.Credential,
            cancellationToken);
}
