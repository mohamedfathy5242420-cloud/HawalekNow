using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Discovery.Discover;

public sealed record DiscoverQuery(SearchOptions Options) : IRequest<Result<SearchResponse>>;
