using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.SaveProductListing;

public sealed class SaveProductListingValidator : AbstractValidator<SaveProductListingCommand>
{
    public SaveProductListingValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.BranchId).NotEmpty();
        RuleFor(value => value.Value).Must(ProductInput.Listing);
    }
}
