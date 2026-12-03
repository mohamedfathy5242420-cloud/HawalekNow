using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.RequestPasswordReset;

public sealed class RequestPasswordResetHandler(IPasswordRecovery service)
    : IRequestHandler<RequestPasswordResetCommand, Result>
{
    public Task<Result> Handle(
        RequestPasswordResetCommand request,
        CancellationToken cancellationToken) =>
        service.RequestAsync(
            request.AccountType,
            request.Email,
            cancellationToken);
}
