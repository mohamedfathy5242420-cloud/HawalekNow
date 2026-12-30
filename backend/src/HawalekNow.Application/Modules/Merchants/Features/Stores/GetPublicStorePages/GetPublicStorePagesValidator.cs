using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetPublicStorePages;

public sealed class GetPublicStorePagesValidator : AbstractValidator<GetPublicStorePagesQuery>
{
    public GetPublicStorePagesValidator()
    {
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 1000);
    }
}
