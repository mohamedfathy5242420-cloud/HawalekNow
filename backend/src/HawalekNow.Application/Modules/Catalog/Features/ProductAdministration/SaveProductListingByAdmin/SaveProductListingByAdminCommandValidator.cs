using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SaveProductListingByAdmin;

public sealed class SaveProductListingByAdminCommandValidator : AbstractValidator<SaveProductListingByAdminCommand>
{
    public SaveProductListingByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && value.BranchId != Guid.Empty
        && AdminProductInput.Listing(value.Value));
}
