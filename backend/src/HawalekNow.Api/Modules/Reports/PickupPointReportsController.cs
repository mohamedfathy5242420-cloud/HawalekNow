using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Reports.Features.Creation.CreatePickupPointReport;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Storage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Reports;

[ApiController, Route("reports/pickup-points/{id:guid}"), Tags("Pickup Point Reports")]
[Authorize(Policy = IdentityPolicies.VerifiedCustomer)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(429, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class PickupPointReportsController(ISender sender) : ControllerBase
{
    [HttpPost, Consumes("multipart/form-data"), EnableRateLimiting(MerchantRateLimits.Mutation)]
    [RequestSizeLimit(ImageStorageLimits.MaxInputBytes + 16384)]
    [RequestFormLimits(MultipartBodyLengthLimit = ImageStorageLimits.MaxInputBytes + 16384)]
    [ProducesResponseType<ReportReceipt>(200), ProducesResponseType<ProblemDetails>(413, "application/problem+json")]
    public async Task<IActionResult> Create(Guid id, [FromForm] PickupPointReportForm value, CancellationToken cancellationToken)
    {
        if (Request.Form.Files.Count > (value.File is null ? 0 : 1) ||
            value.File is not null && value.File.Length is <= 0 or > ImageStorageLimits.MaxInputBytes)
            return ApiProblems.AsObjectResult(ApiProblems.Create(HttpContext, 400));
        await using var stream = value.File?.OpenReadStream();
        var actor = Guid.ParseExact(User.FindFirstValue("sub")!, "N");
        return (await sender.Send(new CreatePickupPointReportCommand(actor, id, value.Reason, value.Note, stream), cancellationToken))
            .ToActionResult(HttpContext);
    }
}
