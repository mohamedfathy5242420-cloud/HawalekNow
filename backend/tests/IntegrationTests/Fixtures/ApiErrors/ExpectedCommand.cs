using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed record ExpectedCommand(ErrorKind Kind) : IRequest<Result>;
