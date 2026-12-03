using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.SaveActivity;

public sealed class SaveActivityValidator : AbstractValidator<SaveActivityCommand>
{
    public SaveActivityValidator()
    {
        RuleFor(value => value.Id).Must(value => value != Guid.Empty);
        RuleFor(value => value.Value).NotNull();
        When(value => value.Value is not null, () =>
        {
            RuleFor(value => value.Value.NameAr).Must(CatalogInput.Name);
            RuleFor(value => value.Value.NameEn).Must(CatalogInput.Name);
            RuleFor(value => value.Value.RowVersion).Must(CatalogInput.Version).When(value => value.Id is not null);
        });
    }
}
