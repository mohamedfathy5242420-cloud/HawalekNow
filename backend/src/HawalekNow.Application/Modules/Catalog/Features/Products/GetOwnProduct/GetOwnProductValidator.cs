using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProduct;

public sealed class GetOwnProductValidator : AbstractValidator<GetOwnProductQuery>
{
    public GetOwnProductValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
    }
}
