using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;
using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UploadProductImageByAdmin;

public sealed class UploadProductImageByAdminCommandValidator : AbstractValidator<UploadProductImageByAdminCommand>
{
    public UploadProductImageByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.Id != Guid.Empty
        && ProductInput.Version(value.RowVersion)
        && value.Input is { CanRead: true }
        && Product.AdminReason(value.Reason));
}
