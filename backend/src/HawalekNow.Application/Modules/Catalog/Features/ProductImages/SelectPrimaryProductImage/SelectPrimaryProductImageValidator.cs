using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.SelectPrimaryProductImage;

public sealed class SelectPrimaryProductImageValidator : AbstractValidator<SelectPrimaryProductImageCommand>
{
    public SelectPrimaryProductImageValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.ImageId).NotEmpty();
        RuleFor(value => value.RowVersion).Must(ProductInput.Version);
    }
}
