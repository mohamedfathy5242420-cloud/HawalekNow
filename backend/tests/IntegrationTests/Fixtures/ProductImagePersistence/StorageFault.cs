using System.Data.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.ProductImagePersistence;

internal sealed class StorageFault(IFileStorage inner, string root, bool collide, Func<Task>? afterRead = null) : IFileStorage
{
    public string? DisplayKey { get; private set; }
    public string? ThumbnailKey { get; private set; }

    public Task<StoredImage> WriteImageAsync(string key, Stream input, CancellationToken cancellationToken) => inner.WriteImageAsync(key, input, cancellationToken);
    public async Task<StoredProductImages> WriteProductImagesAsync(string displayKey, string thumbnailKey, Stream input, CancellationToken cancellationToken)
    {
        DisplayKey = displayKey;
        ThumbnailKey = thumbnailKey;
        if (collide)
        {
            // Initialize only the owned test root, then force an actual second-variant filesystem collision.
            await inner.DeleteOwnedAsync(Guid.NewGuid().ToString("N"), cancellationToken);
            var directory = Path.Combine(root, thumbnailKey + ".png");
            Directory.CreateDirectory(directory);
            await File.WriteAllTextAsync(Path.Combine(directory, "keep.txt"), "foreign-keep", cancellationToken);
        }

        return await inner.WriteProductImagesAsync(displayKey, thumbnailKey, input, cancellationToken);
    }

    public async Task<byte[]?> ReadImageAsync(string key, CancellationToken cancellationToken)
    {
        var bytes = await inner.ReadImageAsync(key, cancellationToken);
        if (afterRead is not null)
            await afterRead();
        return bytes;
    }

    public Task DeleteOwnedAsync(string key, CancellationToken cancellationToken) => inner.DeleteOwnedAsync(key, cancellationToken);
    public IAsyncEnumerable<StoredImage> OldImagesAsync(DateTimeOffset olderThan, CancellationToken cancellationToken) => inner.OldImagesAsync(olderThan, cancellationToken);
}
