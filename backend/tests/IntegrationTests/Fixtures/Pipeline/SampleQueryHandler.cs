using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed class SampleQueryHandler(Probe probe) : IRequestHandler<SampleQuery, int>
{
    public Task<int> Handle(SampleQuery request, CancellationToken cancellationToken)
    {
        probe.HandlerCalls++;
        probe.Tokens.Add(cancellationToken);
        if (probe.Error is not null)
            throw probe.Error;
        return Task.FromResult(42);
    }
}
