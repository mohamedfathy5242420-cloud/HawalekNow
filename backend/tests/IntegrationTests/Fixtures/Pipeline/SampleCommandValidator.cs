using FluentValidation;
using HawalekNow.Application.Shared.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed class SampleCommandValidator : AbstractValidator<SampleCommand>
{
    public SampleCommandValidator(Probe probe)
    {
        RuleFor(request => request.Number).MustAsync((_, token) =>
        {
            probe.Trace.Add("first-validator");
            probe.Tokens.Add(token);
            if (probe.Error is not null)
                throw probe.Error;
            if (probe.Sink is not null)
                Assert.Equal(PipelineLog.Started, probe.Sink.Events.Single().MessageTemplate.Text);
            if (probe.CancelInValidation)
                probe.Cancel?.Cancel();
            token.ThrowIfCancellationRequested();
            return Task.FromResult(true);
        });
        RuleFor(request => request.Number).GreaterThan(0).WithMessage("validation-secret");
    }
}
