using FluentValidation;
using HawalekNow.Application.Shared.Operations.Validation;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.GetOutboxOperations;

public sealed class GetOutboxOperationsValidator : AbstractValidator<GetOutboxOperationsQuery>
{
    public GetOutboxOperationsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.State).Must(OperationalInput.State);
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
