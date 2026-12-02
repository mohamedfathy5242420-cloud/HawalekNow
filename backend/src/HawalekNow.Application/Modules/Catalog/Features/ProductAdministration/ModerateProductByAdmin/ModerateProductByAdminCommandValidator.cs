using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.ModerateProductByAdmin;

public sealed class ModerateProductByAdminCommandValidator : AbstractValidator<ModerateProductByAdminCommand>
{
    public ModerateProductByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && Enum.IsDefined(value.Action)
        && AdminProductInput.Version(value.Value));
}
