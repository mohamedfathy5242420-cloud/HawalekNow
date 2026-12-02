using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.CreateStore;

public sealed class CreateStoreValidator : AbstractValidator<CreateStoreCommand>
{
    public CreateStoreValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null
            && value.ActivityId != Guid.Empty
            && StoreInput.Details(value.Details));
    }
}
