using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.LogoutAll;

public sealed class LogoutAllHandler(IAccountSessionManagement service) : IRequestHandler<LogoutAllCommand, Result>
{
    public Task<Result> Handle(
        LogoutAllCommand request,
        CancellationToken cancellationToken) =>
        service.LogoutAllAsync(
            request.UserId,
            cancellationToken);
}
