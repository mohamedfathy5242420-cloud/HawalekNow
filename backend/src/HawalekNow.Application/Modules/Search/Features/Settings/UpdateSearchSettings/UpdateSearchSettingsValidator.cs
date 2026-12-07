using FluentValidation;
using HawalekNow.Application.Modules.Search.Validation;

namespace HawalekNow.Application.Modules.Search.Features.Settings.UpdateSearchSettings;

public sealed class UpdateSearchSettingsValidator : AbstractValidator<UpdateSearchSettingsCommand>
{
    public UpdateSearchSettingsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Value).Must(SearchSettingsInput.Valid).WithMessage("A current version, explicit setting and bounded reason are required.");
    }
}
