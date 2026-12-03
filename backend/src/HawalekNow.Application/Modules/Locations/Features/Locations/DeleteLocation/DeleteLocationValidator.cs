using FluentValidation;
using HawalekNow.Application.Modules.Locations.Validation;

namespace HawalekNow.Application.Modules.Locations.Features.Locations.DeleteLocation;

public sealed class DeleteLocationValidator : AbstractValidator<DeleteLocationCommand>
{
    public DeleteLocationValidator()
    {
        RuleFor(value => value.Kind).IsInEnum();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.RowVersion).Must(LocationInput.Version);
    }
}
