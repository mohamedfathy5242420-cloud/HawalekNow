using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.ResetPassword;

public sealed class ResetPasswordHandler(IPasswordRecovery service) : IRequestHandler<ResetPasswordCommand, Result>
{
    public Task<Result> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken) =>
        service.ResetAsync(
            request.AccountType,
            request.Email,
            request.Code,
            request.NewPassword,
            cancellationToken);
}
