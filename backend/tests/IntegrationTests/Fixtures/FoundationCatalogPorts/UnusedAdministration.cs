using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationCatalogPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts;

internal sealed class UnusedAdministration : ICatalogAdministration
{
    public Task<Result<ActivityAdminDto>> SaveActivityAsync(Guid? id, ActivityWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<CategoryAdminDto>> SaveCategoryAsync(Guid? id, CategoryWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result> DeleteActivityAsync(Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    public Task<Result> DeleteCategoryAsync(Guid id, string rowVersion, CancellationToken cancellationToken) => throw Unused();
}
