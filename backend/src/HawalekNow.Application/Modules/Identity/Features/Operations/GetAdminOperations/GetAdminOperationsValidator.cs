using FluentValidation;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.GetAdminOperations;

public sealed class GetAdminOperationsValidator : AbstractValidator<GetAdminOperationsQuery>
{
    public GetAdminOperationsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
    }
}
