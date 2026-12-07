using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Discovery.SearchProducts;

public sealed record SearchProductsQuery(SearchOptions Options) : IRequest<Result<SearchPage<ProductSearchResult>>>;
