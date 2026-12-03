using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.EmailConfirmation.VerifyEmailCode;

public sealed class VerifyEmailCodeHandler(IEmailConfirmation service) : IRequestHandler<VerifyEmailCodeCommand, Result>
{
    public Task<Result> Handle(
        VerifyEmailCodeCommand request,
        CancellationToken cancellationToken) =>
        service.VerifyAsync(
            request.AccountType,
            request.Email,
            request.Code,
            cancellationToken);
}
