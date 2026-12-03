using System.Net;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests.Fixtures.ProductAdministrationSecurity;

internal sealed class RevokeAfterRead(IFileStorage inner, Func<Task> revoke) : IFileStorage
{
    public bool ReadActualBytes { get; private set; }

    public Task<StoredImage> WriteImageAsync(string key, Stream content, CancellationToken cancellationToken) => inner.WriteImageAsync(key, content, cancellationToken);
    public Task<StoredProductImages> WriteProductImagesAsync(string displayKey, string thumbnailKey, Stream content, CancellationToken cancellationToken) => inner.WriteProductImagesAsync(displayKey, thumbnailKey, content, cancellationToken);
    public async Task<byte[]?> ReadImageAsync(string key, CancellationToken cancellationToken)
    {
        var bytes = await inner.ReadImageAsync(key, cancellationToken);
        ReadActualBytes = bytes is { Length: > 0 };
        await revoke();
        return bytes;
    }

    public Task DeleteOwnedAsync(string key, CancellationToken cancellationToken) => inner.DeleteOwnedAsync(key, cancellationToken);
    public IAsyncEnumerable<StoredImage> OldImagesAsync(DateTimeOffset olderThan, CancellationToken cancellationToken) => inner.OldImagesAsync(olderThan, cancellationToken);
}
