using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.SaveCategory;

public sealed class SaveCategoryHandler(ICatalogAdministration service)
    : IRequestHandler<SaveCategoryCommand, Result<CategoryAdminDto>>
{
    public Task<Result<CategoryAdminDto>> Handle(
        SaveCategoryCommand request,
        CancellationToken cancellationToken) =>
        service.SaveCategoryAsync(
            request.Id,
            request.Value,
            cancellationToken);
}
