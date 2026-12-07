using HawalekNow.Api.Modules.Search.Models;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Search.Features.Discovery.SearchProducts;
using HawalekNow.Application.Modules.Search.Features.Discovery.Discover;
using HawalekNow.Application.Modules.Search.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Search;

[ApiController, Route("search"), Tags("Search"), AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting(SearchRateLimits.Discovery)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(429, "application/problem+json")]
public sealed class SearchController(ISender sender) : ControllerBase
{
    [HttpGet, ProducesResponseType<SearchResponse>(200)]
    public async Task<IActionResult> Search([FromQuery] SearchRequest request, CancellationToken cancellationToken) =>
        (await sender.Send(new DiscoverQuery(request.ToOptions()), cancellationToken)).ToActionResult(HttpContext);

    [HttpGet("products"), ProducesResponseType<SearchPage<ProductSearchResult>>(200)]
    public async Task<IActionResult> Products([FromQuery] SearchRequest request, CancellationToken cancellationToken) =>
        (await sender.Send(new SearchProductsQuery(request.ToOptions()), cancellationToken)).ToActionResult(HttpContext);
}
