using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Analytics.Features.Interactions.CaptureInteraction;
using HawalekNow.Application.Modules.Analytics.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Analytics;

[ApiController, Route("analytics"), Tags("Analytics Capture"), RequestSizeLimit(2048)]
[AllowAnonymous, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting(SearchRateLimits.Discovery)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(429, "application/problem+json")]
public sealed class AnalyticsController(ISender sender, VisitorIdentity visitors) : ControllerBase
{
    [HttpGet("visitor"), ProducesResponseType(204)]
    public IActionResult InitializeVisitor()
    {
        Response.Headers.CacheControl = "no-store";
        if (!Request.IsHttps)
            return ApiProblems.AsObjectResult(ApiProblems.Create(HttpContext, 403));
        if (User.Identity?.IsAuthenticated != true)
            visitors.Initialize(HttpContext);
        return NoContent();
    }

    [HttpPost("events"), ProducesResponseType(204)]
    public async Task<IActionResult> Capture(AnalyticsWrite value, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        var authenticated = User.Identity?.IsAuthenticated == true;
        var id = authenticated && Guid.TryParseExact(User.FindFirst("sub")?.Value, "N", out var account)
            ? account : visitors.Read(HttpContext);
        if (id is null)
            return ApiProblems.AsObjectResult(ApiProblems.Create(HttpContext, 400));
        // A coarse bot exclusion only; no raw user agent, device data, or IP is retained.
        var agent = Request.Headers.UserAgent.ToString();
        if (new[] { "bot", "crawler", "spider" }.Any(marker => agent.Contains(marker, StringComparison.OrdinalIgnoreCase)))
            return NoContent();
        return (await sender.Send(new CaptureInteractionCommand(new(id.Value, !authenticated), value), cancellationToken)).ToActionResult(HttpContext);
    }
}
