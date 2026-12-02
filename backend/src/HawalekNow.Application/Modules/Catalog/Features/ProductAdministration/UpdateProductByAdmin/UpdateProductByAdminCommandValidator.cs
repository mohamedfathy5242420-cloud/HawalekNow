using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UpdateProductByAdmin;

public sealed class UpdateProductByAdminCommandValidator : AbstractValidator<UpdateProductByAdminCommand>
{
    public UpdateProductByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && AdminProductInput.Update(value.Value));
}
