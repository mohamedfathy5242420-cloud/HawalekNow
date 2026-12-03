using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed class ExpectedCommandHandler : IRequestHandler<ExpectedCommand, Result>
{
    public Task<Result> Handle(
        ExpectedCommand request,
        CancellationToken cancellationToken) =>
        Task.FromResult(Result.Failure(new Error(request.Kind)));
}
