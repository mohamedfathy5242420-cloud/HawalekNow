using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProductImage;

public sealed class GetAdminProductImageQueryValidator : AbstractValidator<GetAdminProductImageQuery>
{
    public GetAdminProductImageQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && value.ImageId != Guid.Empty
        && value.Variant is ("display" or "thumbnail"));
}
