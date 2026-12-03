using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SelectPrimaryProductImageByAdmin;

public sealed class SelectPrimaryProductImageByAdminCommandValidator
    : AbstractValidator<SelectPrimaryProductImageByAdminCommand>
{
    public SelectPrimaryProductImageByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && value.ImageId != Guid.Empty
        && AdminProductInput.Version(value.Value));
}
