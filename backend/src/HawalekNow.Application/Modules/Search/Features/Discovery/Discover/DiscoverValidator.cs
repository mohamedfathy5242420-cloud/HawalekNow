using FluentValidation;
using HawalekNow.Application.Modules.Search.Validation;

namespace HawalekNow.Application.Modules.Search.Features.Discovery.Discover;

public sealed class DiscoverValidator : AbstractValidator<DiscoverQuery>
{
    public DiscoverValidator() => RuleFor(value => value.Options).Must(SearchInput.Valid).WithMessage("Invalid search scope, kind, text, sort or pagination.");
}
