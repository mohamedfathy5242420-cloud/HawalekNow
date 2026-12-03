using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Catalog.Abstractions;

public interface ICatalogQueries
{
    Task<Result<CatalogPage<CatalogOption>>> ActivitiesAsync(
        string language,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<CatalogPage<CatalogOption>>> CategoriesAsync(
        Guid activityId,
        Guid? parentId,
        string language,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<CatalogPage<ActivityAdminDto>>> AdminActivitiesAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<CatalogPage<CategoryAdminDto>>> AdminCategoriesAsync(
        Guid activityId,
        Guid? parentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
