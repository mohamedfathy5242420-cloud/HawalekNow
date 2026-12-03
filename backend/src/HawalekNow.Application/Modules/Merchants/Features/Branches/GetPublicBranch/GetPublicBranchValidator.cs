using FluentValidation;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetPublicBranch;

public sealed class GetPublicBranchValidator : AbstractValidator<GetPublicBranchQuery>
{
    public GetPublicBranchValidator() => RuleFor(value => value.Id).NotEmpty();
}
