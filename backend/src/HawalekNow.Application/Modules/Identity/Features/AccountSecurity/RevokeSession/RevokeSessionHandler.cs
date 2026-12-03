using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.RevokeSession;

public sealed class RevokeSessionHandler(IAccountSessionManagement service)
    : IRequestHandler<RevokeSessionCommand, Result>
{
    public Task<Result> Handle(
        RevokeSessionCommand request,
        CancellationToken cancellationToken) =>
        service.RevokeAsync(
            request.UserId,
            request.SessionId,
            cancellationToken);
}
