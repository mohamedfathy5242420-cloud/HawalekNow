using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStore;

public sealed class ReadAdminStoreValidator : AbstractValidator<ReadAdminStoreQuery>
{
    public ReadAdminStoreValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
    }
}
