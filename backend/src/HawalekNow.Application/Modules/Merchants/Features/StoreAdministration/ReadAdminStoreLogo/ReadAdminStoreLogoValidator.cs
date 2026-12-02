using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStoreLogo;

public sealed class ReadAdminStoreLogoValidator : AbstractValidator<ReadAdminStoreLogoQuery>
{
    public ReadAdminStoreLogoValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
    }
}
