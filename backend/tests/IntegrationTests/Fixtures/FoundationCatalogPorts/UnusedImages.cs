using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationCatalogPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts;

internal sealed class UnusedImages : IProductImageService
{
    public Task<Result<ProductDto>> UploadAsync(Guid actorId, Guid id, string rowVersion, Stream input, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> RemoveAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> SelectPrimaryAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<byte[]>> ReadAsync(Guid? actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken) => throw Unused();
}
