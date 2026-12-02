using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Catalog.Validation;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductImageService(HawalekDbContext context, ProductService products, IFileStorage files, StoredFileLock fileLock, StoredImageCleanup cleanup, StoredImageDeletionIntents deletionIntents, TimeProvider clock) : IProductImageService
{
    public Task<Result<ProductDto>> UploadAsync(Guid actorId, Guid id, string rowVersion, Stream input, CancellationToken cancellationToken) => UploadCoreAsync(actorId, id, rowVersion, input, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminUploadAsync(Guid actorId, Guid id, string rowVersion, Stream input, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? UploadCoreAsync(actorId, id, rowVersion, input, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> UploadCoreAsync(Guid actorId, Guid id, string rowVersion, Stream input, string? reason, CancellationToken cancellationToken)
    {
        if (!Valid(actorId, id, rowVersion) || input is not { CanRead: true })
            return Fail<ProductDto>(ErrorKind.Validation);
        var displayKey = Guid.CreateVersion7().ToString("N");
        var thumbnailKey = Guid.CreateVersion7().ToString("N");
        var attemptedWrite = false;
        var committed = false;
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await products.FindForActorAsync(actorId, id, true, cancellationToken, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var product = owned.Value.Product;
            if (!Matches(product.RowVersion, rowVersion) || product.Images.Count >= 5)
                return Fail<ProductDto>(ErrorKind.Conflict);
            foreach (var key in new[]
            {
                displayKey,
                thumbnailKey
            }.Order(StringComparer.Ordinal))
                await fileLock.AcquireAsync(key, cancellationToken);
            attemptedWrite = true;
            var saved = await files.WriteProductImagesAsync(displayKey, thumbnailKey, input, cancellationToken);
            var now = clock.GetUtcNow();
            var image = product.AddImage(Variant(saved.Display), Variant(saved.Thumbnail), now);
            context.Add(image);
            Touch(product);
            Audit(actorId, "Product.Image.Add", id, now, reason);
            await context.SaveChangesAsync(cancellationToken);
            var dto = await products.DtoAsync(product, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            committed = true;
            return Result<ProductDto>.Success(dto);
        }
        catch (InvalidImageException)
        {
            context.ChangeTracker.Clear();
            return Fail<ProductDto>(ErrorKind.Validation);
        }
        catch (DbUpdateException)
        {
            return Conflict();
        }
        catch (SqlException error) when (IsConflict(error))
        {
            return Conflict();
        }
        catch (IOException)
        {
            context.ChangeTracker.Clear();
            return Fail<ProductDto>(ErrorKind.Unavailable);
        }
        catch (UnauthorizedAccessException)
        {
            context.ChangeTracker.Clear();
            return Fail<ProductDto>(ErrorKind.Unavailable);
        }
        finally
        {
            if (attemptedWrite && !committed)
            {
                // SQL Commit may have succeeded before a transport failure. Never blindly remove these candidates.
                await cleanup.TryCompensateAsync(displayKey);
                await cleanup.TryCompensateAsync(thumbnailKey);
            }
        }
    }

    public Task<Result<ProductDto>> RemoveAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken) => RemoveCoreAsync(actorId, id, imageId, rowVersion, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminRemoveAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? RemoveCoreAsync(actorId, id, imageId, rowVersion, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> RemoveCoreAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, string? reason, CancellationToken cancellationToken)
    {
        if (!Valid(actorId, id, rowVersion) || imageId == Guid.Empty)
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await products.FindForActorAsync(actorId, id, true, cancellationToken, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var product = owned.Value.Product;
            if (!Matches(product.RowVersion, rowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            var image = product.Images.SingleOrDefault(value => value.Id == imageId);
            if (image is null)
                return Fail<ProductDto>(ErrorKind.NotFound);
            var now = clock.GetUtcNow();
            if (!product.RemoveImage(imageId, now))
                return Fail<ProductDto>(ErrorKind.Conflict);
            deletionIntents.Add(image.DisplayKey, actorId);
            deletionIntents.Add(image.ThumbnailKey, actorId);
            // Delete first so promotion cannot conflict with the filtered unique-primary index.
            await context.Set<ProductImage>().Where(value => value.Id == image.Id && value.ProductId == id).ExecuteDeleteAsync(cancellationToken);
            context.Entry(image).State = EntityState.Detached;
            Touch(product);
            Audit(actorId, "Product.Image.Remove", id, now, reason);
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

    public Task<Result<ProductDto>> SelectPrimaryAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken) => SelectPrimaryCoreAsync(actorId, id, imageId, rowVersion, null, cancellationToken);
    internal Task<Result<ProductDto>> AdminSelectPrimaryAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, string reason, CancellationToken cancellationToken) => Product.AdminReason(reason) ? SelectPrimaryCoreAsync(actorId, id, imageId, rowVersion, reason, cancellationToken) : Task.FromResult(Fail<ProductDto>(ErrorKind.Validation));
    private async Task<Result<ProductDto>> SelectPrimaryCoreAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, string? reason, CancellationToken cancellationToken)
    {
        if (!Valid(actorId, id, rowVersion) || imageId == Guid.Empty)
            return Fail<ProductDto>(ErrorKind.Validation);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var owned = await products.FindForActorAsync(actorId, id, true, cancellationToken, administrator: reason is not null);
            if (!owned.IsSuccess)
                return Result<ProductDto>.Failure(owned.Error!);
            var product = owned.Value.Product;
            if (!Matches(product.RowVersion, rowVersion))
                return Fail<ProductDto>(ErrorKind.Conflict);
            var previous = product.Images.SingleOrDefault(value => value.IsPrimary);
            var now = clock.GetUtcNow();
            if (!product.SelectPrimaryImage(imageId, now))
                return Fail<ProductDto>(ErrorKind.NotFound);
            if (previous is not null && previous.Id != imageId)
            {
                // Both writes stay in the owning transaction. EF update ordering cannot guarantee this index constraint.
                await context.Set<ProductImage>().Where(value => value.Id == previous.Id && value.ProductId == id).ExecuteUpdateAsync(set => set.SetProperty(value => value.IsPrimary, false), cancellationToken);
                context.Entry(previous).Property(value => value.IsPrimary).OriginalValue = false;
            }

            Touch(product);
            Audit(actorId, "Product.Image.Primary", id, now, reason);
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

    public Task<Result<byte[]>> ReadAsync(Guid? actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken) => ReadCoreAsync(actorId, id, imageId, variant, false, cancellationToken);
    internal Task<Result<byte[]>> AdminReadAsync(Guid actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken) => ReadCoreAsync(actorId, id, imageId, variant, true, cancellationToken);
    private async Task<Result<byte[]>> ReadCoreAsync(Guid? actorId, Guid id, Guid imageId, string variant, bool administrator, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || id == Guid.Empty || imageId == Guid.Empty || variant is not ("display" or "thumbnail"))
            return Fail<byte[]>(ErrorKind.Validation);
        if (!await CanReadAsync(actorId, id, imageId, administrator, cancellationToken))
            return Fail<byte[]>(ErrorKind.NotFound);
        var image = await context.Set<ProductImage>().AsNoTracking().SingleOrDefaultAsync(value => value.Id == imageId && value.ProductId == id, cancellationToken);
        if (image is null)
            return Fail<byte[]>(ErrorKind.NotFound);
        try
        {
            var bytes = await files.ReadImageAsync(variant == "display" ? image.DisplayKey : image.ThumbnailKey, cancellationToken);
            if (bytes is null || !await CanReadAsync(actorId, id, imageId, administrator, cancellationToken))
                return Fail<byte[]>(ErrorKind.NotFound);
            return Result<byte[]>.Success(bytes);
        }
        catch (IOException)
        {
            return Fail<byte[]>(ErrorKind.Unavailable);
        }
        catch (UnauthorizedAccessException)
        {
            return Fail<byte[]>(ErrorKind.Unavailable);
        }
    }

    private async Task<bool> CanReadAsync(Guid? actorId, Guid id, Guid imageId, bool administrator, CancellationToken cancellationToken)
    {
        if (actorId is { } owner)
        {
            var result = await products.FindForActorAsync(owner, id, false, cancellationToken, administrator: administrator);
            return result.IsSuccess && result.Value.Product.Images.Any(value => value.Id == imageId);
        }

        var published = await products.PublicAsync(id, cancellationToken);
        return published.IsSuccess && published.Value.Images.Any(value => value.Id == imageId);
    }

    private static ImageVariant Variant(StoredImage value) => new(value.Key, value.Width, value.Height, value.Length);
    private static bool Valid(Guid actorId, Guid id, string rowVersion) => actorId != Guid.Empty && id != Guid.Empty && ProductInput.Version(rowVersion);
    private static bool Matches(byte[] actual, string expected) => actual.AsSpan().SequenceEqual(Convert.FromBase64String(expected));
    private void Touch(Product product) => context.Entry(product).Property(value => value.LastUpdatedAt).IsModified = true;
    private void Audit(Guid actorId, string operation, Guid id, DateTimeOffset now, string? reason) => context.Add(AuditEntry.Record(actorId, reason is null ? operation : "Product.Admin." + operation[8..], "Product", id, reason, now));
    private Result<ProductDto> Conflict()
    {
        context.ChangeTracker.Clear();
        return Fail<ProductDto>(ErrorKind.Conflict);
    }

    private static bool IsConflict(SqlException error) => error.Number is 1205 or 1222 or 51003 or 51010 or 51021;
    private static Result<T> Fail<T>(ErrorKind kind) => Result<T>.Failure(new(kind));
}
