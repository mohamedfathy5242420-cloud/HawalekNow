using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed class SampleCommandHandler(Probe probe)
    : IRequestHandler<SampleCommand, string>
{
    public Task<string> Handle(SampleCommand request, CancellationToken cancellationToken)
    {
        probe.HandlerCalls++;
        probe.Trace.Add("handler");
        probe.Tokens.Add(cancellationToken);
        if (probe.Sink is not null)
            Assert.Single(probe.Sink.Events);
        if (!probe.CancelInValidation)
            probe.Cancel?.Cancel();
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult("result-secret");
    }
}
