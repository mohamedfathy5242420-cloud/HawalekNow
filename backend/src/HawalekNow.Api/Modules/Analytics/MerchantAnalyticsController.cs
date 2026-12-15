using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Application.Modules.Analytics.Features.Merchant.GetProductAnalytics;
using HawalekNow.Application.Modules.Analytics.Features.Merchant.GetStoreAnalytics;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Modules.Identity.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HawalekNow.Api.Modules.Analytics;

[ApiController, Route("me/analytics/stores/{storeId:guid}"), Tags("Merchant Analytics")]
[Authorize(Policy = IdentityPolicies.VerifiedMerchantSetup)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
public sealed class MerchantAnalyticsController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");

    [HttpGet, ProducesResponseType<StoreAnalyticsDto>(200)]
    public async Task<IActionResult> Store(Guid storeId, CancellationToken cancellationToken) =>
        (await sender.Send(new GetStoreAnalyticsQuery(Actor, storeId), cancellationToken)).ToActionResult(HttpContext);

    [HttpGet("products"), ProducesResponseType<ProductAnalyticsPage>(200)]
    public async Task<IActionResult> Products(Guid storeId, CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        (await sender.Send(new GetProductAnalyticsQuery(Actor, storeId, page, pageSize), cancellationToken)).ToActionResult(HttpContext);
}
