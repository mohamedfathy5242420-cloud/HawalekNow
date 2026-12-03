using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.RecoverAccount;

public sealed class RecoverAccountHandler(IAccountLifecycle service) : IRequestHandler<RecoverAccountCommand, Result>
{
    public Task<Result> Handle(
        RecoverAccountCommand request,
        CancellationToken cancellationToken) =>
        service.RecoverAsync(
            request.AccountType,
            request.Email,
            request.Code,
            cancellationToken);
}
