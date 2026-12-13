using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReports;
using HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReport;
using HawalekNow.Application.Modules.Reports.Features.Review.GetReportAttachment;
using HawalekNow.Application.Modules.Reports.Features.Review.ReviewReport;
using HawalekNow.Application.Modules.Reports.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Reports;

[ApiController, Route("admin/reports"), Tags("Admin Reports"), Authorize(Policy = IdentityPolicies.AdminOnly)]
[RequestSizeLimit(16384), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(429, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class AdminReportsController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");
    [HttpGet, ProducesResponseType<ReportPage>(200)]
    public async Task<IActionResult> List(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        (await sender.Send(new GetAdminReportsQuery(Actor, page, pageSize), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("{id:guid}"), ProducesResponseType<AdminReportDto>(200)]
    public async Task<IActionResult> Read(Guid id, CancellationToken cancellationToken) =>
        (await sender.Send(new GetAdminReportQuery(Actor, id), cancellationToken)).ToActionResult(HttpContext);
    [HttpPut("{id:guid}/review"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<AdminReportDto>(200)]
    public async Task<IActionResult> Review(Guid id, ReportReviewRequest value, CancellationToken cancellationToken) =>
        (await sender.Send(new ReviewReportCommand(Actor, id, value.Status, value.RowVersion, value.Reason), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("{id:guid}/attachment"), ProducesResponseType<FileContentResult>(200, "image/png")]
    public async Task<IActionResult> Attachment(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetReportAttachmentQuery(Actor, id), cancellationToken);
        if (!result.IsSuccess)
            return result.ToActionResult(HttpContext);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(result.Value, "image/png");
    }
}
