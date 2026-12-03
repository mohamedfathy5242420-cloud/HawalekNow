using System.Collections.Immutable;
using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Catalog.Validation;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductLifecycleService(HawalekDbContext context, ProductService products, IStoreContentAccess stores, OutboxWriter outbox, PayloadProtection protection, TimeProvider clock) : IProductLifecycleService
{
    public Task<Result<ProductDto>> DeleteAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => DeleteCoreAsync(actorId, id, rowVersion, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminDeleteAsync(Guid actorId, Guid id, string rowVersion, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? DeleteCoreAsync(actorId, id, rowVersion, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> DeleteCoreAsync(Guid actorId, Guid id, string rowVersion, string? reason, CancellationToken cancellationToken)
    {
        if (!Valid(actorId, id, rowVersion))
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await products.FindForActorAsync(actorId, id, true, cancellationToken, allowTrashMutation: true, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var product = owned.Value.Product;
            if (!Matches(product.RowVersion, rowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            var before = product.Status.ToString();
            var now = clock.GetUtcNow();
            if (!product.RequestDelete(actorId, now))
                return Fail<ProductDto>(ErrorKind.Conflict);
            outbox.Add(ProductDeletionScheduleHandler.KindName, protection.Protect(ProductDeletionScheduleHandler.KindName, new ProductDeletionSchedulePayload(id, product.DeletionGeneration!.Value)), owned.Value.Access.OwnerUserId);
            Touch(product);
            context.Add(AuditEntry.Record(actorId, reason is null ? "Product.Delete" : "Product.Admin.Delete", "Product", id, reason, now, before, "Trash"));
            await context.SaveChangesAsync(cancellationToken);
            var dto = await products.DtoAsync(product, cancellationToken);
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

    public Task<Result<ProductDto>> RestoreAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => RestoreCoreAsync(actorId, id, rowVersion, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminRestoreAsync(Guid actorId, Guid id, string rowVersion, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? RestoreCoreAsync(actorId, id, rowVersion, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> RestoreCoreAsync(Guid actorId, Guid id, string rowVersion, string? reason, CancellationToken cancellationToken)
    {
        if (!Valid(actorId, id, rowVersion))
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await products.FindForActorAsync(actorId, id, true, cancellationToken, allowTrashMutation: true, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var (product, access) = owned.Value;
            var now = clock.GetUtcNow();
            if (!Matches(product.RowVersion, rowVersion) || !product.CanRestore(now))
                return Fail<ProductDto>(ErrorKind.Conflict);
            var facts = new ProductPublicationFacts(false, 0, false);
            if (product.Status == ProductStatus.Published)
            {
                var categoryValid = product.CategoryId is not null && await products.CategoryAsync(product.CategoryId, access.ActivityId, cancellationToken);
                facts = await products.FactsAsync(product, categoryValid, cancellationToken);
            }

            now = clock.GetUtcNow(); // Category/tree waits must not extend the restoration deadline.
            if (!product.Restore(facts, now))
                return Fail<ProductDto>(ErrorKind.Conflict);
            Touch(product);
            context.Add(AuditEntry.Record(actorId, reason is null ? "Product.Restore" : "Product.Admin.Restore", "Product", id, reason, now, "Trash", product.Status.ToString()));
            await context.SaveChangesAsync(cancellationToken);
            var dto = await products.DtoAsync(product, cancellationToken);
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

    public async Task<Result<CatalogPage<ProductTrashDto>>> TrashAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || storeId == Guid.Empty || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            return Fail<CatalogPage<ProductTrashDto>>(ErrorKind.Validation);
        var access = await stores.OwnerAsync(actorId, storeId, false, cancellationToken);
        if (!access.IsSuccess)
            return Result<CatalogPage<ProductTrashDto>>.Failure(access.Error!);
        var rows = await context.Set<Product>().AsNoTracking().Include(value => value.Images).Where(value => value.StoreId == storeId && value.DeletedAt != null).OrderBy(value => value.PurgeAt).ThenBy(value => value.Id).Skip((page - 1) * pageSize).Take(pageSize + 1).ToListAsync(cancellationToken);
        var items = rows.Take(pageSize).Select(value => new ProductTrashDto(value.Id, value.StoreId, value.Name, value.Status.ToString(), value.DeletedAt!.Value, value.PurgeAt!.Value, Convert.ToBase64String(value.RowVersion), value.Images.OrderBy(image => image.Position).Select(image => new ProductImageDto(image.Id, image.Position, image.IsPrimary, image.DisplayWidth, image.DisplayHeight)).ToImmutableArray())).ToImmutableArray();
        return Result<CatalogPage<ProductTrashDto>>.Success(new(items, page, pageSize, rows.Count > pageSize));
    }

    private static bool Valid(Guid actorId, Guid id, string version) => actorId != Guid.Empty && id != Guid.Empty && ProductInput.Version(version);
    private static bool Matches(byte[] actual, string expected) => actual.AsSpan().SequenceEqual(Convert.FromBase64String(expected));
    private static bool IsConflict(SqlException error) => error.Number is 1205 or 1222 or 51003 or 51010;
    private void Touch(Product product) => context.Entry(product).Property(value => value.LastUpdatedAt).IsModified = true;
    private Result<ProductDto> Conflict()
    {
        context.ChangeTracker.Clear();
        return Fail<ProductDto>(ErrorKind.Conflict);
    }

    private static Result<T> Fail<T>(ErrorKind kind) => Result<T>.Failure(new(kind));
}
