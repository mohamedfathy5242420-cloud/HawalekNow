using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Search.Abstractions;

public interface ISearchService
{
    Task<Result<SearchPage<ProductSearchResult>>> SearchAsync(SearchOptions options, CancellationToken cancellationToken);
    Task<Result<SearchResponse>> DiscoverAsync(SearchOptions options, CancellationToken cancellationToken);
}
