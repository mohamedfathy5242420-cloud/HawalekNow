using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed class SecretCommandHandler : IRequestHandler<SecretCommand, Result<int>>
{
    public Task<Result<int>> Handle(
        SecretCommand request,
        CancellationToken cancellationToken) =>
        throw new InvalidOperationException("exception-secret password-secret otp-secret token-secret");
}
