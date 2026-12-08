using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Discovery.SearchProducts;

public sealed class SearchProductsHandler(ISearchService service) : IRequestHandler<SearchProductsQuery, Result<SearchPage<ProductSearchResult>>>
{
    public Task<Result<SearchPage<ProductSearchResult>>> Handle(SearchProductsQuery request, CancellationToken cancellationToken) =>
        service.SearchAsync(request.Options, cancellationToken);
}
