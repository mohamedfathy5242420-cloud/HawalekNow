using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.RestoreProduct;

public sealed class RestoreProductValidator : AbstractValidator<RestoreProductCommand>
{
    public RestoreProductValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.RowVersion).Must(ProductInput.Version);
    }
}
