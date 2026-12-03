using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.RequestAccountRecovery;

public sealed class RequestAccountRecoveryHandler(IAccountLifecycle service)
    : IRequestHandler<RequestAccountRecoveryCommand, Result>
{
    public Task<Result> Handle(
        RequestAccountRecoveryCommand request,
        CancellationToken cancellationToken) =>
        service.RequestRecoveryAsync(
            request.AccountType,
            request.Email,
            cancellationToken);
}
