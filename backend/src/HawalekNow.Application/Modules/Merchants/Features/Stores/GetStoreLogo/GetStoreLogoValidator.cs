using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetStoreLogo;

public sealed class GetStoreLogoValidator : AbstractValidator<GetStoreLogoQuery>
{
    public GetStoreLogoValidator()
    {
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.ActorId).Must(value => value is null || value != Guid.Empty);
    }
}
