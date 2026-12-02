using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed record SecretCommand(string Mode, SecretInput Input) : IRequest<Result<int>>;
