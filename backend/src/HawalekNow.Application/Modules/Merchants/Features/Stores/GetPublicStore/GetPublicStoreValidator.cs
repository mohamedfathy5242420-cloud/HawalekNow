using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetPublicStore;

public sealed class GetPublicStoreValidator : AbstractValidator<GetPublicStoreQuery>
{
    public GetPublicStoreValidator() => RuleFor(value => value.Id).NotEmpty();
}
