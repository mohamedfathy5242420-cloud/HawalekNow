using System.Collections.Immutable;
using HawalekNow.Application.Modules.Catalog;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductDraftService(HawalekDbContext context, IStoreContentAccess stores, CatalogTreeLock treeLock, TimeProvider clock) : IProductDraftService
{
    public async Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, ProductCreateWrite value, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || storeId == Guid.Empty || value is null || !ProductInput.Text(value.Name, value.Details, value.Notes, value.CategoryId)) return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var access = await stores.OwnerAsync(actorId, storeId, true, cancellationToken);
            if (!access.IsSuccess) return Result<ProductDto>.Failure(access.Error!);
            if (!await CategoryAsync(value.CategoryId, access.Value.ActivityId, cancellationToken)) return Fail<ProductDto>(ErrorKind.Validation);
            _ = ProductText.TryCreate(value.Name, value.Details, value.Notes, out var text);
            var now = clock.GetUtcNow(); var product = Product.Create(storeId, text!, value.CategoryId, now); context.Add(product);
            Audit(actorId, "Product.CreateDraft", product.Id, now);
            await context.SaveChangesAsync(cancellationToken); var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken); return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException) { return Conflict(); }
        catch (SqlException error) when (IsConflict(error)) { return Conflict(); }
    }

    public async Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, ProductUpdateWrite value, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || value is null || !ProductInput.Version(value.RowVersion) || !ProductInput.Text(value.Name, value.Details, value.Notes, value.CategoryId)) return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await FindOwnedAsync(actorId, id, true, cancellationToken);
            if (!owned.IsSuccess) return Result<ProductDto>.Failure(owned.Error!);
            var (product, access) = owned.Value;
            if (!Matches(product.RowVersion, value.RowVersion) || product.Status != ProductStatus.Draft) return Fail<ProductDto>(ErrorKind.Conflict);
            if (!await CategoryAsync(value.CategoryId, access.ActivityId, cancellationToken)) return Fail<ProductDto>(ErrorKind.Validation);
            _ = ProductText.TryCreate(value.Name, value.Details, value.Notes, out var text);
            var now = clock.GetUtcNow(); product.Update(text!, value.CategoryId, now); Touch(product);
            Audit(actorId, "Product.EditDraft", id, now);
            await context.SaveChangesAsync(cancellationToken); var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken); return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException) { return Conflict(); }
        catch (SqlException error) when (IsConflict(error)) { return Conflict(); }
    }

    public async Task<Result<ProductDto>> OwnAsync(Guid actorId, Guid id, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty) return Fail<ProductDto>(ErrorKind.Validation);
        var owned = await FindOwnedAsync(actorId, id, false, cancellationToken);
        return owned.IsSuccess ? Result<ProductDto>.Success(await DtoAsync(owned.Value.Product, cancellationToken)) : Result<ProductDto>.Failure(owned.Error!);
    }

    public async Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingWrite value, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || branchId == Guid.Empty || !ProductInput.Listing(value)) return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await FindOwnedAsync(actorId, id, true, cancellationToken);
            if (!owned.IsSuccess) return Result<ProductDto>.Failure(owned.Error!);
            var product = owned.Value.Product;
            if (!Matches(product.RowVersion, value.ProductRowVersion) || product.Status != ProductStatus.Draft) return Fail<ProductDto>(ErrorKind.Conflict);
            if (!await stores.BranchBelongsInsideTransactionAsync(product.StoreId, branchId, cancellationToken)) return Fail<ProductDto>(ErrorKind.Validation);
            var listing = await context.Set<ProductListing>().SingleOrDefaultAsync(item => item.ProductId == id && item.BranchId == branchId, cancellationToken);
            var now = clock.GetUtcNow(); var availability = Enum.Parse<ProductAvailability>(value.Availability, true);
            var create = listing is null;
            if (listing is null)
            {
                if (value.ListingRowVersion is not null) return Fail<ProductDto>(ErrorKind.Conflict);
                listing = ProductListing.Create(id, product.StoreId, branchId, value.Price!.Value, availability, now); context.Add(listing);
            }
            else
            {
                if (value.ListingRowVersion is null || !Matches(listing.RowVersion, value.ListingRowVersion)) return Fail<ProductDto>(ErrorKind.Conflict);
                listing.Update(value.Price!.Value, availability, now);
                context.Entry(listing).Property(item => item.LastUpdatedAt).IsModified = true;
            }
            product.MoveToDraft(now); Touch(product);
            Audit(actorId, create ? "Product.Listing.CreateDraft" : "Product.Listing.EditDraft", id, now);
            await context.SaveChangesAsync(cancellationToken); var dto = await DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken); return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException) { return Conflict(); }
        catch (SqlException error) when (IsConflict(error)) { return Conflict(); }
    }

    private async Task<Result<(Product Product, StoreContentAccessInfo Access)>> FindOwnedAsync(Guid actorId, Guid id, bool mutation, CancellationToken cancellationToken)
    {
        var storeId = await context.Set<Product>().AsNoTracking().Where(value => value.Id == id).Select(value => (Guid?)value.StoreId).SingleOrDefaultAsync(cancellationToken);
        if (storeId is null) return Fail<(Product, StoreContentAccessInfo)>(ErrorKind.NotFound);
        var access = await stores.OwnerAsync(actorId, storeId.Value, mutation, cancellationToken);
        if (!access.IsSuccess) return Result<(Product, StoreContentAccessInfo)>.Failure(access.Error!);
        var query = context.Set<Product>().Include(value => value.Images).Where(value => value.Id == id && value.StoreId == storeId.Value);
        var product = await (mutation ? query : query.AsNoTracking()).SingleOrDefaultAsync(cancellationToken);
        if (product is null) return Fail<(Product, StoreContentAccessInfo)>(ErrorKind.NotFound);
        if (mutation) await context.Entry(product).ReloadAsync(cancellationToken);
        return Result<(Product, StoreContentAccessInfo)>.Success((product, access.Value));
    }

    private async Task<bool> CategoryAsync(Guid? categoryId, Guid activityId, CancellationToken cancellationToken)
    {
        if (categoryId is null) return true;
        await treeLock.AcquireAsync(cancellationToken);
        if (!await context.Set<Activity>().AnyAsync(value => value.Id == activityId && value.IsActive, cancellationToken)) return false;
        var seen = new HashSet<Guid>(); var current = categoryId;
        while (current is not null)
        {
            if (!seen.Add(current.Value)) return false;
            var category = await context.Set<Category>().AsNoTracking().SingleOrDefaultAsync(value => value.Id == current.Value && value.ActivityId == activityId && value.IsActive, cancellationToken);
            if (category is null) return false; current = category.ParentId;
        }
        return true;
    }

    private async Task<ProductDto> DtoAsync(Product product, CancellationToken cancellationToken)
    {
        var listings = await context.Set<ProductListing>().AsNoTracking().Where(value => value.ProductId == product.Id).OrderBy(value => value.BranchId).ToListAsync(cancellationToken);
        return new(product.Id, product.StoreId, product.CategoryId, product.Name, product.Details, product.Notes, product.Status.ToString(), product.CreatedAt, product.LastUpdatedAt,
            Convert.ToBase64String(product.RowVersion), product.Images.OrderBy(value => value.Position).Select(value => new ProductImageDto(value.Id, value.Position, value.IsPrimary, value.DisplayWidth, value.DisplayHeight)).ToImmutableArray(),
            listings.Select(value => new ProductListingDto(value.Id, value.BranchId, value.Price, value.Availability.ToString(), value.LastUpdatedAt, Convert.ToBase64String(value.RowVersion))).ToImmutableArray());
    }
    private void Touch(Product product) => context.Entry(product).Property(value => value.LastUpdatedAt).IsModified = true;
    private void Audit(Guid actorId, string operation, Guid id, DateTimeOffset now) => context.Add(AuditEntry.Record(actorId, operation, "Product", id, null, now));
    private Result<ProductDto> Conflict() { context.ChangeTracker.Clear(); return Fail<ProductDto>(ErrorKind.Conflict); }
    private static bool Matches(byte[] actual, string expected) => actual.AsSpan().SequenceEqual(Convert.FromBase64String(expected));
    private static bool IsConflict(SqlException error) => error.Number is 1205 or 1222 or 51003 or 51010;
    private static Result<T> Fail<T>(ErrorKind kind) => Result<T>.Failure(new(kind));
}
