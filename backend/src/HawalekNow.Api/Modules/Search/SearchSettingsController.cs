using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Search.Features.Settings.GetSearchSettings;
using HawalekNow.Application.Modules.Search.Features.Settings.UpdateSearchSettings;
using HawalekNow.Application.Modules.Search.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Search;

[ApiController, Route("admin/search/settings"), Tags("Search Admin"), Authorize(Policy = IdentityPolicies.AdminOnly), RequestSizeLimit(8192)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
public sealed class SearchSettingsController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");

    [HttpGet, ProducesResponseType<SearchSettingsDto>(200)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        (await sender.Send(new GetSearchSettingsQuery(Actor), cancellationToken)).ToActionResult(HttpContext);

    [HttpPut, EnableRateLimiting(ReferenceDataRateLimits.Mutation), ProducesResponseType<SearchSettingsDto>(200)]
    [ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
    public async Task<IActionResult> Update(SearchSettingsWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new UpdateSearchSettingsCommand(Actor, value), cancellationToken)).ToActionResult(HttpContext);
}
