using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.RemoveProductListingByAdmin;

public sealed class RemoveProductListingByAdminCommandValidator : AbstractValidator<RemoveProductListingByAdminCommand>
{
    public RemoveProductListingByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && value.BranchId != Guid.Empty
        && AdminProductInput.RemoveListing(value.Value));
}
