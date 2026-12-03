using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.GetProductTrash;

public sealed class GetProductTrashValidator : AbstractValidator<GetProductTrashQuery>
{
    public GetProductTrashValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
