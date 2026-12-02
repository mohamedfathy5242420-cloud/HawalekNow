using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProduct;

public sealed class GetAdminProductQueryValidator : AbstractValidator<GetAdminProductQuery>
{
    public GetAdminProductQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty);
}
