using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Discovery.Discover;

public sealed class DiscoverHandler(ISearchService service) : IRequestHandler<DiscoverQuery, Result<SearchResponse>>
{
    public Task<Result<SearchResponse>> Handle(DiscoverQuery request, CancellationToken cancellationToken) =>
        service.DiscoverAsync(request.Options, cancellationToken);
}
