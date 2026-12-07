using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationSearchPorts;

internal sealed class UnusedSearch : ISearchService
{
    public Task<Result<SearchPage<ProductSearchResult>>> SearchAsync(SearchOptions options, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<Result<SearchResponse>> DiscoverAsync(SearchOptions options, CancellationToken cancellationToken) => throw new NotSupportedException();
}
