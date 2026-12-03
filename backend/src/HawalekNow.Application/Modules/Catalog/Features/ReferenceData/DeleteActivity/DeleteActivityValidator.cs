using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.DeleteActivity;

public sealed class DeleteActivityValidator : AbstractValidator<DeleteActivityCommand>
{
    public DeleteActivityValidator()
    {
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.RowVersion).Must(CatalogInput.Version);
    }
}
