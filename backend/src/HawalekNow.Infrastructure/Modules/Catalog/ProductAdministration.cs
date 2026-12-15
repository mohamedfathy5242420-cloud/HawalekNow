using System.Collections.Immutable;
using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Catalog.Validation;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductAdministration(HawalekDbContext context, ProductService products, ProductImageService images, ProductLifecycleService lifecycle, IStoreContentAccess stores, IAccountAccess identities, TimeProvider clock) : IProductAdministration
{
    public Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, AdminProductCreateWrite value, CancellationToken cancellationToken) => AdminProductInput.Create(value) ? products.AdminCreateAsync(actorId, storeId, value.Details, value.Reason, cancellationToken) : Invalid();
    public Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, AdminProductUpdateWrite value, CancellationToken cancellationToken) => AdminProductInput.Update(value) ? products.AdminUpdateAsync(actorId, id, value.Details, value.Reason, cancellationToken) : Invalid();
    public Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingWrite value, CancellationToken cancellationToken) => AdminProductInput.Listing(value) ? products.AdminSaveListingAsync(actorId, id, branchId, value.Details, value.Reason, cancellationToken) : Invalid();
    public Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingRemoveWrite value, CancellationToken cancellationToken) => AdminProductInput.RemoveListing(value) ? products.AdminRemoveListingAsync(actorId, id, branchId, value.Details, value.Reason, cancellationToken) : Invalid();
    public Task<Result<ProductDto>> ModerateAsync(Guid actorId, Guid id, ProductAdminAction action, AdminProductVersionWrite value, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || !Enum.IsDefined(action) || !AdminProductInput.Version(value))
            return Invalid();
        return action switch
        {
            ProductAdminAction.Hide => HideAsync(actorId, id, value, cancellationToken),
            ProductAdminAction.Publish => products.AdminPublishAsync(actorId, id, value.RowVersion, value.Reason, cancellationToken),
            ProductAdminAction.Delete => lifecycle.AdminDeleteAsync(actorId, id, value.RowVersion, value.Reason, cancellationToken),
            ProductAdminAction.Restore => lifecycle.AdminRestoreAsync(actorId, id, value.RowVersion, value.Reason, cancellationToken),
            _ => Invalid()
        };
    }

    public Task<Result<ProductDto>> UploadImageAsync(Guid actorId, Guid id, string rowVersion, Stream input, string reason, CancellationToken cancellationToken) => images.AdminUploadAsync(actorId, id, rowVersion, input, reason, cancellationToken);
    public Task<Result<ProductDto>> RemoveImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => AdminProductInput.Version(value) ? images.AdminRemoveAsync(actorId, id, imageId, value.RowVersion, value.Reason, cancellationToken) : Invalid();
    public Task<Result<ProductDto>> SelectPrimaryImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => AdminProductInput.Version(value) ? images.AdminSelectPrimaryAsync(actorId, id, imageId, value.RowVersion, value.Reason, cancellationToken) : Invalid();
    public Task<Result<byte[]>> ReadImageAsync(Guid actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken) => images.AdminReadAsync(actorId, id, imageId, variant, cancellationToken);
    public async Task<Result<ProductDto>> ReadAsync(Guid actorId, Guid id, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty)
            return Fail<ProductDto>(ErrorKind.Validation);
        var result = await products.FindForActorAsync(actorId, id, false, cancellationToken, administrator: true);
        return result.IsSuccess ? Result<ProductDto>.Success(await products.DtoAsync(result.Value.Product, cancellationToken)) : Result<ProductDto>.Failure(result.Error!);
    }

    public async Task<Result<CatalogPage<ProductDto>>> ListAsync(Guid actorId, Guid storeId, bool? trash, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || storeId == Guid.Empty || !AdminProductInput.Page(page, pageSize))
            return Fail<CatalogPage<ProductDto>>(ErrorKind.Validation);
        var access = await stores.AdminAsync(actorId, storeId, false, cancellationToken);
        if (!access.IsSuccess)
            return Result<CatalogPage<ProductDto>>.Failure(access.Error!);
        var query = context.Set<Product>().AsNoTracking().Include(value => value.Images).Where(value => value.StoreId == storeId);
        if (trash is { } deleted)
            query = query.Where(value => (value.DeletedAt != null) == deleted);
        var rows = await query.OrderBy(value => value.Id).Skip((page - 1) * pageSize).Take(pageSize + 1).ToArrayAsync(cancellationToken);
        var items = ImmutableArray.CreateBuilder<ProductDto>();
        foreach (var row in rows.Take(pageSize))
            items.Add(await products.DtoAsync(row, cancellationToken));
        return Result<CatalogPage<ProductDto>>.Success(new(items.ToImmutable(), page, pageSize, rows.Length > pageSize));
    }

    public async Task<Result<CatalogPage<ProductAuditDto>>> AuditAsync(Guid actorId, Guid id, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || !AdminProductInput.Page(page, pageSize))
            return Fail<CatalogPage<ProductAuditDto>>(ErrorKind.Validation);
        if (await identities.FindAsync(actorId, cancellationToken) is not { AccountType: "Admin", IsActive: true, EmailConfirmed: true })
            return Fail<CatalogPage<ProductAuditDto>>(ErrorKind.Forbidden);
        var rows = await context.Set<AuditEntry>().AsNoTracking().Where(value => value.TargetKind == "Product" && value.TargetId == id).OrderByDescending(value => value.OccurredAt).ThenBy(value => value.Id).Skip((page - 1) * pageSize).Take(pageSize + 1).Select(value => new ProductAuditDto(value.Id, value.ActorId, value.Operation, value.TargetId, value.Reason, value.OccurredAt, value.PreviousState, value.CurrentState, HawalekNow.Infrastructure.Shared.Auditing.AuditService.ReadValues(value.PreviousValues), HawalekNow.Infrastructure.Shared.Auditing.AuditService.ReadValues(value.CurrentValues))).ToArrayAsync(cancellationToken);
        return Result<CatalogPage<ProductAuditDto>>.Success(new(rows.Take(pageSize).ToImmutableArray(), page, pageSize, rows.Length > pageSize));
    }

    private async Task<Result<ProductDto>> HideAsync(Guid actorId, Guid id, AdminProductVersionWrite value, CancellationToken cancellationToken)
    {
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var result = await products.FindForActorAsync(actorId, id, true, cancellationToken, administrator: true);
            if (!result.IsSuccess)
                return Result<ProductDto>.Failure(result.Error!);
            var product = result.Value.Product;
            if (!product.RowVersion.AsSpan().SequenceEqual(Convert.FromBase64String(value.RowVersion)))
                return Fail<ProductDto>(ErrorKind.Conflict);
            var before = product.IsHidden ? "Hidden" : product.Status.ToString();
            var now = clock.GetUtcNow();
            if (!product.SetHidden(true, value.Reason, now))
                return Fail<ProductDto>(ErrorKind.Conflict);
            context.Entry(product).Property(item => item.LastUpdatedAt).IsModified = true;
            context.Add(AuditEntry.Record(actorId, "Product.Admin.Hide", "Product", id, value.Reason, now, before, "Hidden"));
            await context.SaveChangesAsync(cancellationToken);
            var dto = await products.DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<ProductDto>.Success(dto);
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Fail<ProductDto>(ErrorKind.Conflict);
        }
        catch (SqlException error) when (error.Number is 1205 or 1222 or 51003 or 51010)
        {
            context.ChangeTracker.Clear();
            return Fail<ProductDto>(ErrorKind.Conflict);
        }
    }

    private static Task<Result<ProductDto>> Invalid() => Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private static Result<T> Fail<T>(ErrorKind kind) => Result<T>.Failure(new(kind));
}
