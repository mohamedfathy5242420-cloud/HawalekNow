using FluentValidation;
using FluentValidation.Results;

namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed class SecretCommandValidator : AbstractValidator<SecretCommand>
{
    public SecretCommandValidator()
    {
        RuleFor(command => command).Custom((command, context) =>
        {
            if (command.Mode != "validation")
                return;
            foreach (var value in new[]
            {
                command.Input.Password,
                command.Input.OTP,
                command.Input.Tokens
            }

            )
                context.AddFailure(new ValidationFailure("Password-" + value, "validation-secret " + value, value) { ErrorCode = "code-" + value, CustomState = command.Input });
        });
    }
}
