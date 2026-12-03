using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.RemoveProductListing;

public sealed class RemoveProductListingValidator : AbstractValidator<RemoveProductListingCommand>
{
    public RemoveProductListingValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.BranchId).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null
            && ProductInput.Version(value.ProductRowVersion)
            && ProductInput.Version(value.ListingRowVersion));
    }
}
