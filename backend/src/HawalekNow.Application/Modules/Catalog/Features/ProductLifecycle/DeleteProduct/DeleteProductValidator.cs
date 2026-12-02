using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.DeleteProduct;

public sealed class DeleteProductValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.RowVersion).Must(ProductInput.Version);
    }
}
