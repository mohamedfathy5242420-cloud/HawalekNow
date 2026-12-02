using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductImages.GetProductImage;

public sealed class GetProductImageValidator : AbstractValidator<GetProductImageQuery>
{
    public GetProductImageValidator()
    {
        RuleFor(value => value.ActorId).Must(value => value != Guid.Empty);
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.ImageId).NotEmpty();
        RuleFor(value => value.Variant).Must(value => value is "display" or "thumbnail");
    }
}
