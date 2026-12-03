using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetProductAudit;

public sealed class GetProductAuditQueryValidator : AbstractValidator<GetProductAuditQuery>
{
    public GetProductAuditQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && AdminProductInput.Page(
                value.Page,
                value.PageSize));
}
