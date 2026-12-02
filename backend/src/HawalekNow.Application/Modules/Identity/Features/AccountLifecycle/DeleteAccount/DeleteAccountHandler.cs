using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.DeleteAccount;

public sealed class DeleteAccountHandler(IAccountLifecycle service) : IRequestHandler<DeleteAccountCommand, Result>
{
    public Task<Result> Handle(
        DeleteAccountCommand request,
        CancellationToken cancellationToken) =>
        service.DeleteAsync(
            request.UserId,
            request.Password,
            cancellationToken);
}
