using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.RemoveProductImage;

public sealed class RemoveProductImageValidator : AbstractValidator<RemoveProductImageCommand>
{
    public RemoveProductImageValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.ImageId).NotEmpty();
        RuleFor(value => value.RowVersion).Must(ProductInput.Version);
    }
}
