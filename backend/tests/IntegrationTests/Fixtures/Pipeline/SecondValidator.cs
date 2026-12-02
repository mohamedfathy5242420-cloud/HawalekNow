using FluentValidation;

namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed class SecondValidator : AbstractValidator<SampleCommand>
{
    public SecondValidator(Probe probe)
    {
        RuleFor(request => request.Number).MustAsync((value, token) =>
        {
            probe.Trace.Add("second-validator");
            probe.Tokens.Add(token);
            return Task.FromResult(value >= 0);
        }).WithMessage("validation-secret");
    }
}
