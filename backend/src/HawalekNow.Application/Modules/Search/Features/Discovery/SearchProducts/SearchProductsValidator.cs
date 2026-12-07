using FluentValidation;
using HawalekNow.Application.Modules.Search.Validation;

namespace HawalekNow.Application.Modules.Search.Features.Discovery.SearchProducts;

public sealed class SearchProductsValidator : AbstractValidator<SearchProductsQuery>
{
    public SearchProductsValidator() => RuleFor(value => value.Options).Must(SearchInput.Valid).WithMessage("Invalid search scope, text, sort or pagination.");
}
