using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.RemoveProductImageByAdmin;

public sealed class RemoveProductImageByAdminCommandValidator : AbstractValidator<RemoveProductImageByAdminCommand>
{
    public RemoveProductImageByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && value.ImageId != Guid.Empty
        && AdminProductInput.Version(value.Value));
}
