using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProduct;

public sealed class GetPublicProductValidator : AbstractValidator<GetPublicProductQuery>
{
    public GetPublicProductValidator() => RuleFor(value => value.Id).NotEmpty();
}
