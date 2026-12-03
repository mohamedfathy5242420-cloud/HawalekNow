using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.EmailConfirmation.RequestEmailCode;

public sealed class RequestEmailCodeHandler(IEmailConfirmation service)
    : IRequestHandler<RequestEmailCodeCommand, Result>
{
    public Task<Result> Handle(
        RequestEmailCodeCommand request,
        CancellationToken cancellationToken) =>
        service.RequestAsync(
            request.AccountType,
            request.Email,
            cancellationToken);
}
