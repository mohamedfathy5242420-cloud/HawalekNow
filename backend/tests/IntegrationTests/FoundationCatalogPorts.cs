using HawalekNow.Application.Modules.Catalog;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

// P01 pipeline/logger/error hosts validate DI without SQL or business endpoints.
// These ports must never be invoked; Catalog HTTP and concurrency tests use the real implementations.
public static class FoundationCatalogPorts
{
    public static IServiceCollection AddFoundationCatalogPorts(this IServiceCollection services) =>
        services.AddScoped<ICatalogAdministration, UnusedAdministration>().AddScoped<ICatalogQueries, UnusedQueries>()
            .AddScoped<IProductService, UnusedProductDrafts>().AddScoped<IProductImageService, UnusedImages>().AddScoped<IProductLifecycleService, UnusedLifecycle>().AddScoped<IProductAdministration, UnusedProductAdministration>();
    private sealed class UnusedProductAdministration : IProductAdministration
    {
        public Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, AdminProductCreateWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, AdminProductUpdateWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingRemoveWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> ModerateAsync(Guid actorId, Guid id, ProductAdminAction action, AdminProductVersionWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> UploadImageAsync(Guid actorId, Guid id, string rowVersion, Stream input, string reason, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> RemoveImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> SelectPrimaryImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> ReadAsync(Guid actorId, Guid id, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<CatalogPage<ProductDto>>> ListAsync(Guid actorId, Guid storeId, bool? trash, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<CatalogPage<ProductAuditDto>>> AuditAsync(Guid actorId, Guid id, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<byte[]>> ReadImageAsync(Guid actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken) => throw Unused();
    }
    private sealed class UnusedLifecycle : IProductLifecycleService
    {
        public Task<Result<ProductDto>> DeleteAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> RestoreAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<CatalogPage<ProductTrashDto>>> TrashAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    }
    private sealed class UnusedImages : IProductImageService
    {
        public Task<Result<ProductDto>> UploadAsync(Guid actorId, Guid id, string rowVersion, Stream input, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> RemoveAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> SelectPrimaryAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<byte[]>> ReadAsync(Guid? actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken) => throw Unused();
    }
    private sealed class UnusedProductDrafts : IProductService
    {
        public Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, ProductCreateWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, ProductUpdateWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> OwnAsync(Guid actorId, Guid id, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> PublishAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingRemoveWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<PublicProductDto>> PublicAsync(Guid id, CancellationToken cancellationToken) => throw Unused();
    }
    private sealed class UnusedAdministration : ICatalogAdministration
    {
        public Task<Result<ActivityAdminDto>> SaveActivityAsync(Guid? id, ActivityWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<CategoryAdminDto>> SaveCategoryAsync(Guid? id, CategoryWrite value, CancellationToken cancellationToken) => throw Unused();
        public Task<Result> DeleteActivityAsync(Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
        public Task<Result> DeleteCategoryAsync(Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    }
    private sealed class UnusedQueries : ICatalogQueries
    {
        public Task<Result<CatalogPage<CatalogOption>>> ActivitiesAsync(string language, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<CatalogPage<CatalogOption>>> CategoriesAsync(Guid activityId, Guid? parentId, string language, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<CatalogPage<ActivityAdminDto>>> AdminActivitiesAsync(int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
        public Task<Result<CatalogPage<CategoryAdminDto>>> AdminCategoriesAsync(Guid activityId, Guid? parentId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    }
    private static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
