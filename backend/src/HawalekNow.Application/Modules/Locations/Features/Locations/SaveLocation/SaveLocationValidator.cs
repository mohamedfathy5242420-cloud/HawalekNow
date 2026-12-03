using FluentValidation;
using HawalekNow.Application.Modules.Locations.Validation;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.SaveLocation;

public sealed class SaveLocationValidator : AbstractValidator<SaveLocationCommand>
{
    public SaveLocationValidator()
    {
        RuleFor(value => value.Kind).IsInEnum();
        RuleFor(value => value.Id).Must(value => value != Guid.Empty);
        RuleFor(value => value.Value).NotNull();
        When(value => value.Value is not null, () =>
        {
            RuleFor(value => value.Value.NameAr).Must(LocationInput.Name);
            RuleFor(value => value.Value.NameEn).Must(LocationInput.Name);
            RuleFor(value => value).Must(value => LocationInput.Parents(
                        value.Kind,
                        value.Value.GovernorateId,
                        value.Value.CityId));
            RuleFor(value => value.Value.RowVersion).Must(LocationInput.Version).When(value => value.Id is not null);
        });
    }
}
