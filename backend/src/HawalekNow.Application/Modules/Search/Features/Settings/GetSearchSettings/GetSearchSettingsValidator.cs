using FluentValidation;

namespace HawalekNow.Application.Modules.Search.Features.Settings.GetSearchSettings;

public sealed class GetSearchSettingsValidator : AbstractValidator<GetSearchSettingsQuery>
{
    public GetSearchSettingsValidator() => RuleFor(value => value.ActorId).NotEmpty();
}
