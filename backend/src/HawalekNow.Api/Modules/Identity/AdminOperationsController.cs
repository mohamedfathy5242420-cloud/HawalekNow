using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Identity.Features.Operations.GetAdminOperations;
using HawalekNow.Application.Modules.Identity.Features.Operations.GetOutboxOperations;
using HawalekNow.Application.Modules.Identity.Features.Operations.RetryOutbox;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Identity;

[ApiController, Route("admin/operations"), Tags("Admin Operations"), Authorize(Policy = IdentityPolicies.AdminOnly)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(429, "application/problem+json")]
public sealed class AdminOperationsController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");

    [HttpGet, ProducesResponseType<AdminOperationsDto>(200)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken) =>
        (await sender.Send(new GetAdminOperationsQuery(Actor), cancellationToken)).ToActionResult(HttpContext);

    [HttpGet("outbox"), ProducesResponseType<OutboxOperationalPage>(200)]
    public async Task<IActionResult> Outbox(CancellationToken cancellationToken, [FromQuery] string? state = null,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        (await sender.Send(new GetOutboxOperationsQuery(Actor, state, page, pageSize), cancellationToken)).ToActionResult(HttpContext);

    [HttpPost("outbox/{id:guid}/retry"), RequestSizeLimit(4096), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType(204)]
    public async Task<IActionResult> Retry(Guid id, OutboxRetryWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new RetryOutboxCommand(Actor, id, value), cancellationToken)).ToActionResult(HttpContext);
}
