using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.CreateProductByAdmin;

public sealed class CreateProductByAdminCommandValidator : AbstractValidator<CreateProductByAdminCommand>
{
    public CreateProductByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.StoreId != Guid.Empty
        && AdminProductInput.Create(value.Value));
}
