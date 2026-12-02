using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Catalog.Features.ProductImages.GetProductImage;
using HawalekNow.Application.Modules.Catalog.Features.ProductImages.RemoveProductImage;
using HawalekNow.Application.Modules.Catalog.Features.ProductImages.SelectPrimaryProductImage;
using HawalekNow.Application.Modules.Catalog.Features.ProductImages.UploadProductImage;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Shared.Storage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Catalog;

[ApiController, Route("merchants/products/{id:guid}/images"), Tags("Merchant Product Images"), Authorize(Policy = IdentityPolicies.VerifiedMerchantSetup)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class MerchantProductImageController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");

    [HttpPost, Consumes("multipart/form-data"), EnableRateLimiting(MerchantRateLimits.Mutation)]
    [RequestSizeLimit(ImageStorageLimits.ProductMaxInputBytes + 8192), RequestFormLimits(MultipartBodyLengthLimit = ImageStorageLimits.ProductMaxInputBytes + 8192)]
    [ProducesResponseType<ProductDto>(200), ProducesResponseType<ProblemDetails>(413, "application/problem+json")]
    public async Task<IActionResult> Upload(Guid id, [FromForm] ProductImageForm value, CancellationToken cancellationToken)
    {
        if (value.File is null || value.File.Length is <= 0 or > ImageStorageLimits.ProductMaxInputBytes)
            return ApiProblems.AsObjectResult(ApiProblems.Create(HttpContext, 400));
        await using var stream = value.File.OpenReadStream();
        return (await sender.Send(new UploadProductImageCommand(Actor, id, value.RowVersion, stream), cancellationToken)).ToActionResult(HttpContext);
    }

    [HttpDelete("{imageId:guid}"), RequestSizeLimit(8192), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Remove(Guid id, Guid imageId, ProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new RemoveProductImageCommand(Actor, id, imageId, value.RowVersion), cancellationToken)).ToActionResult(HttpContext);
    [HttpPut("{imageId:guid}/primary"), RequestSizeLimit(8192), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Primary(Guid id, Guid imageId, ProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new SelectPrimaryProductImageCommand(Actor, id, imageId, value.RowVersion), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("{imageId:guid}/{variant}"), ProducesResponseType<FileContentResult>(200, "image/png")]
    public async Task<IActionResult> Read(Guid id, Guid imageId, string variant, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductImageQuery(Actor, id, imageId, variant), cancellationToken);
        if (!result.IsSuccess)
            return result.ToActionResult(HttpContext);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(result.Value, "image/png");
    }
}

[ApiController, Route("products/{id:guid}/images/{imageId:guid}/{variant}"), Tags("Public Product Images"), AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class PublicProductImageController(ISender sender) : ControllerBase
{
    [HttpGet, ProducesResponseType<FileContentResult>(200, "image/png")]
    public async Task<IActionResult> Read(Guid id, Guid imageId, string variant, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductImageQuery(null, id, imageId, variant), cancellationToken);
        if (!result.IsSuccess)
            return result.ToActionResult(HttpContext);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(result.Value, "image/png");
    }
}
