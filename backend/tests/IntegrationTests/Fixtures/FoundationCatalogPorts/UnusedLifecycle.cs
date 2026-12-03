using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationCatalogPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts;

internal sealed class UnusedLifecycle : IProductLifecycleService
{
    public Task<Result<ProductDto>> DeleteAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ProductDto>> RestoreAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<CatalogPage<ProductTrashDto>>> TrashAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
}
