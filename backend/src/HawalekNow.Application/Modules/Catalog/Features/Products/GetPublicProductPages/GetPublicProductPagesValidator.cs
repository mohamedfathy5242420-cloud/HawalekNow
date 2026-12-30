using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProductPages;

public sealed class GetPublicProductPagesValidator : AbstractValidator<GetPublicProductPagesQuery>
{
    public GetPublicProductPagesValidator()
    {
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 1000);
    }
}
