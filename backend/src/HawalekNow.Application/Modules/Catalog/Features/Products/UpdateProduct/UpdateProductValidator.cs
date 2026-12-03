using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.UpdateProduct;

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null
            && ProductInput.Version(value.RowVersion)
            && ProductInput.Text(
                value.Name,
                value.Details,
                value.Notes,
                value.CategoryId));
    }
}
