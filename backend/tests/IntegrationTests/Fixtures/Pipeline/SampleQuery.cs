using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed record SampleQuery : IRequest<int>;
