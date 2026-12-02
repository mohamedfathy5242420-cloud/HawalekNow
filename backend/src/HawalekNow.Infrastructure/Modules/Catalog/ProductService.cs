using System.Collections.Immutable;
using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Catalog.Validation;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductService(HawalekDbContext context, IStoreContentAccess stores, CatalogTreeLock treeLock, TimeProvider clock) : IProductService
{
    public async Task<Result<CatalogPage<ProductListItemDto>>> ListAsync(
        Guid actorId,
        Guid storeId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || storeId == Guid.Empty || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            return Fail<CatalogPage<ProductListItemDto>>(ErrorKind.Validation);
        var access = await stores.OwnerAsync(actorId, storeId, false, cancellationToken);
        if (!access.IsSuccess)
            return Result<CatalogPage<ProductListItemDto>>.Failure(access.Error!);
        var products = await context.Set<Product>().AsNoTracking()
            .Where(value => value.StoreId == access.Value.StoreId && value.DeletedAt == null &&
                (value.Status == ProductStatus.Draft || value.Status == ProductStatus.Published))
            .OrderBy(value => value.CreatedAt).ThenBy(value => value.Id)
            .Skip((page - 1) * pageSize).Take(pageSize + 1)
            .Select(value => new
            {
                value.Id,
                value.StoreId,
                value.CategoryId,
                value.Name,
                value.Status,
                value.CreatedAt,
                value.LastUpdatedAt,
                value.RowVersion,
                value.IsHidden,
                value.HiddenReason,
                PrimaryImage = value.Images.Where(image => image.IsPrimary)
                    .Select(image => new ProductImageDto(image.Id, image.Position, image.IsPrimary, image.DisplayWidth, image.DisplayHeight))
                    .FirstOrDefault()
            }).ToListAsync(cancellationToken);
        var items = products.Take(pageSize).Select(value => new ProductListItemDto(
            value.Id, value.StoreId, value.CategoryId, value.Name, value.Status.ToString(),
            value.CreatedAt, value.LastUpdatedAt, Convert.ToBase64String(value.RowVersion),
            value.PrimaryImage, value.IsHidden, value.HiddenReason)).ToImmutableArray();
        return Result<CatalogPage<ProductListItemDto>>.Success(new(items, page, pageSize, products.Count > pageSize));
    }

    public Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, ProductCreateWrite value, CancellationToken cancellationToken) => CreateCoreAsync(actorId, storeId, value, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminCreateAsync(Guid actorId, Guid storeId, ProductCreateWrite value, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? CreateCoreAsync(actorId, storeId, value, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> CreateCoreAsync(Guid actorId, Guid storeId, ProductCreateWrite value, string? reason, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || storeId == Guid.Empty || value is null || !ProductInput.Text(value.Name, value.Details, value.Notes, value.CategoryId))
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var access = reason is null ? await stores.OwnerAsync(actorId, storeId, true, cancellationToken) : await stores.AdminAsync(actorId, storeId, true, cancellationToken);
            if (!access.IsSuccess)
                return Result<ProductDto>.Failure(access.Error!);
            if (!await CategoryAsync(value.CategoryId, access.Value.ActivityId, cancellationToken))
                return Fail<ProductDto>(ErrorKind.Validation);
            _ = ProductText.TryCreate(value.Name, value.Details, value.Notes, out var text);
            var now = clock.GetUtcNow();
            var product = Product.Create(storeId, text!, value.CategoryId, now);
            context.Add(product);
            Audit(actorId, "Product.CreateDraft", product.Id, now, reason);
            await context.SaveChangesAsync(cancellationToken);
            var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException)
        {
            return Conflict();
        }
        catch (SqlException error) when (IsConflict(error))
        {
            return Conflict();
        }
    }

    public Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, ProductUpdateWrite value, CancellationToken cancellationToken) => UpdateCoreAsync(actorId, id, value, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminUpdateAsync(Guid actorId, Guid id, ProductUpdateWrite value, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? UpdateCoreAsync(actorId, id, value, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> UpdateCoreAsync(Guid actorId, Guid id, ProductUpdateWrite value, string? reason, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || value is null || !ProductInput.Version(value.RowVersion) || !ProductInput.Text(value.Name, value.Details, value.Notes, value.CategoryId))
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await FindForActorAsync(actorId, id, true, cancellationToken, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var (product, access) = owned.Value;
            if (!Matches(product.RowVersion, value.RowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            if (product.Status == ProductStatus.Published && value.CategoryId is null)
                return Fail<ProductDto>(ErrorKind.Validation);
            if (!await CategoryAsync(value.CategoryId, access.ActivityId, cancellationToken))
                return Fail<ProductDto>(ErrorKind.Validation);
            if (product.Status == ProductStatus.Published && !product.ContentReady(await FactsAsync(product, true, cancellationToken)))
                return Fail<ProductDto>(ErrorKind.Validation);
            _ = ProductText.TryCreate(value.Name, value.Details, value.Notes, out var text);
            var now = clock.GetUtcNow();
            product.Update(text!, value.CategoryId, now);
            Touch(product);
            Audit(actorId, product.Status == ProductStatus.Draft ? "Product.EditDraft" : "Product.Edit", id, now, reason);
            await context.SaveChangesAsync(cancellationToken);
            var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException)
        {
            return Conflict();
        }
        catch (SqlException error) when (IsConflict(error))
        {
            return Conflict();
        }
    }

    public async Task<Result<ProductDto>> OwnAsync(Guid actorId, Guid id, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty)
            return Fail<ProductDto>(ErrorKind.Validation);
        var owned = await FindForActorAsync(actorId, id, false, cancellationToken);
        return owned.IsSuccess ? Result<ProductDto>.Success(await DtoAsync(owned.Value.Product, cancellationToken)) : Result<ProductDto>.Failure(owned.Error!);
    }

    public Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingWrite value, CancellationToken cancellationToken) => SaveListingCoreAsync(actorId, id, branchId, value, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminSaveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingWrite value, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? SaveListingCoreAsync(actorId, id, branchId, value, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> SaveListingCoreAsync(Guid actorId, Guid id, Guid branchId, ProductListingWrite value, string? reason, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || branchId == Guid.Empty || !ProductInput.Listing(value))
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await FindForActorAsync(actorId, id, true, cancellationToken, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var product = owned.Value.Product;
            if (!Matches(product.RowVersion, value.ProductRowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            if (!await stores.BranchBelongsInsideTransactionAsync(product.StoreId, branchId, cancellationToken))
                return Fail<ProductDto>(ErrorKind.Validation);
            var listing = await context.Set<ProductListing>().SingleOrDefaultAsync(item => item.ProductId == id && item.BranchId == branchId, cancellationToken);
            var now = clock.GetUtcNow();
            var availability = Enum.Parse<ProductAvailability>(value.Availability, true);
            var create = listing is null;
            if (listing is null)
            {
                if (value.ListingRowVersion is not null)
                    return Fail<ProductDto>(ErrorKind.Conflict);
                listing = ProductListing.Create(id, product.StoreId, branchId, value.Price!.Value, availability, now);
                context.Add(listing);
            }
            else
            {
                if (value.ListingRowVersion is null || !Matches(listing.RowVersion, value.ListingRowVersion))
                    return Fail<ProductDto>(ErrorKind.Conflict);
                listing.Update(value.Price!.Value, availability, now);
                context.Entry(listing).Property(item => item.LastUpdatedAt).IsModified = true;
            }

            product.MarkUpdated(now);
            Touch(product);
            var operation = create ? "Product.Listing.Create" : "Product.Listing.Edit";
            Audit(actorId, product.Status == ProductStatus.Draft ? operation + "Draft" : operation, id, now, reason);
            await context.SaveChangesAsync(cancellationToken);
            var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException)
        {
            return Conflict();
        }
        catch (SqlException error) when (IsConflict(error))
        {
            return Conflict();
        }
    }

    internal async Task<Result<(Product Product, StoreContentAccessInfo Access)>> FindForActorAsync(Guid actorId, Guid id, bool mutation, CancellationToken cancellationToken, bool allowTrashMutation = false, bool administrator = false)
    {
        var storeId = await context.Set<Product>().AsNoTracking().Where(value => value.Id == id).Select(value => (Guid?)value.StoreId).SingleOrDefaultAsync(cancellationToken);
        if (storeId is null)
            return Fail<(Product, StoreContentAccessInfo)>(ErrorKind.NotFound);
        var access = administrator ? await stores.AdminAsync(actorId, storeId.Value, mutation, cancellationToken) : await stores.OwnerAsync(actorId, storeId.Value, mutation, cancellationToken);
        if (!access.IsSuccess)
            return Result<(Product, StoreContentAccessInfo)>.Failure(access.Error!);
        var query = context.Set<Product>().Include(value => value.Images).Where(value => value.Id == id && value.StoreId == storeId.Value);
        var product = await (mutation ? query : query.AsNoTracking()).SingleOrDefaultAsync(cancellationToken);
        if (product is null)
            return Fail<(Product, StoreContentAccessInfo)>(ErrorKind.NotFound);
        if (mutation)
            await context.Entry(product).ReloadAsync(cancellationToken);
        if (mutation && !allowTrashMutation && product.DeletedAt is not null)
            return Fail<(Product, StoreContentAccessInfo)>(ErrorKind.NotFound);
        return Result<(Product, StoreContentAccessInfo)>.Success((product, access.Value));
    }

    internal async Task<bool> CategoryAsync(Guid? categoryId, Guid activityId, CancellationToken cancellationToken)
    {
        if (categoryId is null)
            return true;
        await treeLock.AcquireAsync(cancellationToken);
        return await CategoryValidAsync(categoryId.Value, activityId, cancellationToken);
    }

    private async Task<bool> CategoryValidAsync(Guid categoryId, Guid activityId, CancellationToken cancellationToken)
    {
        if (!await context.Set<Activity>().AnyAsync(value => value.Id == activityId && value.IsActive, cancellationToken))
            return false;
        var seen = new HashSet<Guid>();
        Guid? current = categoryId;
        while (current is not null)
        {
            if (!seen.Add(current.Value))
                return false;
            var category = await context.Set<Category>().AsNoTracking().SingleOrDefaultAsync(value => value.Id == current.Value && value.ActivityId == activityId && value.IsActive, cancellationToken);
            if (category is null)
                return false;
            current = category.ParentId;
        }

        return true;
    }

    internal async Task<ProductPublicationFacts> FactsAsync(Product product, bool categoryValid, CancellationToken cancellationToken)
    {
        var listings = await context.Set<ProductListing>().AsNoTracking().Where(value => value.ProductId == product.Id).ToListAsync(cancellationToken);
        var valid = listings.All(value => value.StoreId == product.StoreId && value.Price >= 0 && Enum.IsDefined(value.Availability));
        foreach (var listing in listings)
            valid &= await stores.BranchBelongsInsideTransactionAsync(product.StoreId, listing.BranchId, cancellationToken);
        return new(categoryValid, listings.Count, valid);
    }

    public Task<Result<ProductDto>> PublishAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => PublishCoreAsync(actorId, id, rowVersion, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminPublishAsync(Guid actorId, Guid id, string rowVersion, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? PublishCoreAsync(actorId, id, rowVersion, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> PublishCoreAsync(Guid actorId, Guid id, string rowVersion, string? reason, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || !ProductInput.Version(rowVersion))
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await FindForActorAsync(actorId, id, true, cancellationToken, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var (product, access) = owned.Value;
            if (!Matches(product.RowVersion, rowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            if (!access.CanPublish || (reason is null && product.IsHidden))
                return Fail<ProductDto>(ErrorKind.Forbidden);
            var categoryValid = product.CategoryId is not null && await CategoryAsync(product.CategoryId, access.ActivityId, cancellationToken);
            var now = clock.GetUtcNow();
            if (!product.TryPublish(access.CanPublish, await FactsAsync(product, categoryValid, cancellationToken), now))
                return Fail<ProductDto>(ErrorKind.Validation);
            if (reason is not null)
                product.SetHidden(false, reason, now);
            Touch(product);
            Audit(actorId, "Product.Publish", id, now, reason);
            await context.SaveChangesAsync(cancellationToken);
            var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException)
        {
            return Conflict();
        }
        catch (SqlException error) when (IsConflict(error))
        {
            return Conflict();
        }
    }

    public Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingRemoveWrite value, CancellationToken cancellationToken) => RemoveListingCoreAsync(actorId, id, branchId, value, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminRemoveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingRemoveWrite value, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? RemoveListingCoreAsync(actorId, id, branchId, value, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> RemoveListingCoreAsync(Guid actorId, Guid id, Guid branchId, ProductListingRemoveWrite value, string? reason, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || branchId == Guid.Empty || value is null || !ProductInput.Version(value.ProductRowVersion) || !ProductInput.Version(value.ListingRowVersion))
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await FindForActorAsync(actorId, id, true, cancellationToken, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var product = owned.Value.Product;
            if (!Matches(product.RowVersion, value.ProductRowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            var listing = await context.Set<ProductListing>().SingleOrDefaultAsync(item => item.ProductId == id && item.BranchId == branchId, cancellationToken);
            if (listing is null)
                return Fail<ProductDto>(ErrorKind.NotFound);
            if (!Matches(listing.RowVersion, value.ListingRowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            if (product.Status == ProductStatus.Published && await context.Set<ProductListing>().CountAsync(item => item.ProductId == id, cancellationToken) <= 1)
                return Fail<ProductDto>(ErrorKind.Conflict);
            var now = clock.GetUtcNow();
            context.Remove(listing);
            product.MarkUpdated(now);
            Touch(product);
            Audit(actorId, "Product.Listing.Remove", id, now, reason);
            await context.SaveChangesAsync(cancellationToken);
            var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException)
        {
            return Conflict();
        }
        catch (SqlException error) when (IsConflict(error))
        {
            return Conflict();
        }
    }

    public async Task<Result<PublicProductDto>> PublicAsync(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return Fail<PublicProductDto>(ErrorKind.Validation);
        var product = await context.Set<Product>().AsNoTracking().Include(value => value.Images).SingleOrDefaultAsync(value => value.Id == id && value.Status == ProductStatus.Published && value.DeletedAt == null && !value.IsHidden, cancellationToken);
        if (product is null)
            return Fail<PublicProductDto>(ErrorKind.NotFound);
        var listings = await context.Set<ProductListing>().AsNoTracking().Where(value => value.ProductId == id).OrderBy(value => value.BranchId).ToListAsync(cancellationToken);
        var store = await stores.PublicAsync(product.StoreId, listings.Select(value => value.BranchId).ToArray(), cancellationToken);
        if (store is null)
            return Fail<PublicProductDto>(ErrorKind.NotFound);
        var categoryValid = product.CategoryId is not null && await CategoryValidAsync(product.CategoryId.Value, store.ActivityId, cancellationToken);
        var validListings = listings.All(value => value.StoreId == product.StoreId && value.Price >= 0 && Enum.IsDefined(value.Availability) && store.BranchIds.Contains(value.BranchId));
        if (!product.ContentReady(new(categoryValid, listings.Count, validListings)))
            return Fail<PublicProductDto>(ErrorKind.NotFound);
        return Result<PublicProductDto>.Success(new(product.Id, product.StoreId, product.CategoryId!.Value, product.Name, product.Details, product.Notes, product.LastUpdatedAt, product.Images.OrderBy(value => value.Position).Select(value => new ProductImageDto(value.Id, value.Position, value.IsPrimary, value.DisplayWidth, value.DisplayHeight)).ToImmutableArray(), listings.Select(value => new PublicProductListingDto(value.BranchId, value.Price, value.Availability.ToString(), value.LastUpdatedAt)).ToImmutableArray()));
    }

    internal async Task<ProductDto> DtoAsync(Product product, CancellationToken cancellationToken)
    {
        var listings = await context.Set<ProductListing>().AsNoTracking().Where(value => value.ProductId == product.Id).OrderBy(value => value.BranchId).ToListAsync(cancellationToken);
        return new(product.Id, product.StoreId, product.CategoryId, product.Name, product.Details, product.Notes, product.Status.ToString(), product.CreatedAt, product.LastUpdatedAt, Convert.ToBase64String(product.RowVersion), product.Images.OrderBy(value => value.Position).Select(value => new ProductImageDto(value.Id, value.Position, value.IsPrimary, value.DisplayWidth, value.DisplayHeight)).ToImmutableArray(), listings.Select(value => new ProductListingDto(value.Id, value.BranchId, value.Price, value.Availability.ToString(), value.LastUpdatedAt, Convert.ToBase64String(value.RowVersion))).ToImmutableArray(), product.DeletedAt, product.PurgeAt, product.IsHidden, product.HiddenReason);
    }

    private void Touch(Product product) => context.Entry(product).Property(value => value.LastUpdatedAt).IsModified = true;
    private void Audit(Guid actorId, string operation, Guid id, DateTimeOffset now, string? reason) => context.Add(AuditEntry.Record(actorId, reason is null ? operation : "Product.Admin." + operation[8..], "Product", id, reason, now));
    private Result<ProductDto> Conflict()
    {
        context.ChangeTracker.Clear();
        return Fail<ProductDto>(ErrorKind.Conflict);
    }

    private static bool Matches(byte[] actual, string expected) => actual.AsSpan().SequenceEqual(Convert.FromBase64String(expected));
    private static bool IsConflict(SqlException error) => error.Number is 1205 or 1222 or 51003 or 51010;
    private static Result<T> Fail<T>(ErrorKind kind) => Result<T>.Failure(new(kind));
}
