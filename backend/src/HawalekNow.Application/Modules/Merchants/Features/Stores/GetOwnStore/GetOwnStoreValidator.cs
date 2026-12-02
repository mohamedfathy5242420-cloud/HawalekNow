using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetOwnStore;

public sealed class GetOwnStoreValidator : AbstractValidator<GetOwnStoreQuery>
{
    public GetOwnStoreValidator() => RuleFor(value => value.ActorId).NotEmpty();
}
