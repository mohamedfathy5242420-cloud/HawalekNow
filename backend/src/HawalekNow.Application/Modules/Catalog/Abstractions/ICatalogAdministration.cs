using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Catalog.Abstractions;

public interface ICatalogAdministration
{
    Task<Result<ActivityAdminDto>> SaveActivityAsync(
        Guid? id,
        ActivityWrite value,
        CancellationToken cancellationToken);
    Task<Result<CategoryAdminDto>> SaveCategoryAsync(
        Guid? id,
        CategoryWrite value,
        CancellationToken cancellationToken);
    Task<Result> DeleteActivityAsync(Guid id, string rowVersion, CancellationToken cancellationToken);
    Task<Result> DeleteCategoryAsync(Guid id, string rowVersion, CancellationToken cancellationToken);
}
