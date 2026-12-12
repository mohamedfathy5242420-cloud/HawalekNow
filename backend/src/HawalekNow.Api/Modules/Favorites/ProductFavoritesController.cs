using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Favorites.Features.Products.SetProductFavorite;
using HawalekNow.Application.Modules.Favorites.Features.Products.GetProductFavorites;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Modules.Identity.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Favorites;

[ApiController, Route("me/favorites/products"), Tags("Product Favorites")]
[Authorize(Policy = IdentityPolicies.VerifiedCustomer)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(429, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class ProductFavoritesController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");

    [HttpGet, ProducesResponseType<FavoritePage>(200)]
    public async Task<IActionResult> List(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        (await sender.Send(new GetProductFavoritesQuery(Actor, page, pageSize), cancellationToken)).ToActionResult(HttpContext);

    [HttpPut("{id:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType(204)]
    public async Task<IActionResult> Save(Guid id, CancellationToken cancellationToken) =>
        (await sender.Send(new SetProductFavoriteCommand(Actor, id, true), cancellationToken)).ToActionResult(HttpContext);

    [HttpDelete("{id:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType(204)]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken) =>
        (await sender.Send(new SetProductFavoriteCommand(Actor, id, false), cancellationToken)).ToActionResult(HttpContext);
}
