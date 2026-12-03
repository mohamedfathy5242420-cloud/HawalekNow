using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.CreateProductByAdmin;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProduct;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProductImage;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProducts;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetProductAudit;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.ModerateProductByAdmin;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.RemoveProductImageByAdmin;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.RemoveProductListingByAdmin;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SaveProductListingByAdmin;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.SelectPrimaryProductImageByAdmin;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UpdateProductByAdmin;
using HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.UploadProductImageByAdmin;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Shared.Storage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Catalog;

[ApiController, Route("admin"), Tags("Admin Products"), Authorize(Policy = IdentityPolicies.AdminOnly), RequestSizeLimit(65536)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class ProductAdministrationController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");

    [HttpPost("stores/{storeId:guid}/products"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Create(Guid storeId, AdminProductCreateWrite value, CancellationToken cancellationToken) => (await sender.Send(new CreateProductByAdminCommand(Actor, storeId, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("stores/{storeId:guid}/products"), ProducesResponseType<CatalogPage<ProductDto>>(200)]
    public async Task<IActionResult> List(Guid storeId, CancellationToken cancellationToken, bool? trash = null, int page = 1, int pageSize = 20) => (await sender.Send(new GetAdminProductsQuery(Actor, storeId, trash, page, pageSize), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("products/{id:guid}"), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Read(Guid id, CancellationToken cancellationToken) => (await sender.Send(new GetAdminProductQuery(Actor, id), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("products/{id:guid}/audit"), ProducesResponseType<CatalogPage<ProductAuditDto>>(200)]
    public async Task<IActionResult> Audit(Guid id, CancellationToken cancellationToken, int page = 1, int pageSize = 20) => (await sender.Send(new GetProductAuditQuery(Actor, id, page, pageSize), cancellationToken)).ToActionResult(HttpContext);
    [HttpPut("products/{id:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Update(Guid id, AdminProductUpdateWrite value, CancellationToken cancellationToken) => (await sender.Send(new UpdateProductByAdminCommand(Actor, id, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPut("products/{id:guid}/listings/{branchId:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Listing(Guid id, Guid branchId, AdminProductListingWrite value, CancellationToken cancellationToken) => (await sender.Send(new SaveProductListingByAdminCommand(Actor, id, branchId, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpDelete("products/{id:guid}/listings/{branchId:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> RemoveListing(Guid id, Guid branchId, AdminProductListingRemoveWrite value, CancellationToken cancellationToken) => (await sender.Send(new RemoveProductListingByAdminCommand(Actor, id, branchId, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPost("products/{id:guid}/hide"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Hide(Guid id, AdminProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new ModerateProductByAdminCommand(Actor, id, ProductAdminAction.Hide, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPost("products/{id:guid}/publish"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Publish(Guid id, AdminProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new ModerateProductByAdminCommand(Actor, id, ProductAdminAction.Publish, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpDelete("products/{id:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Delete(Guid id, AdminProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new ModerateProductByAdminCommand(Actor, id, ProductAdminAction.Delete, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPost("products/{id:guid}/restore"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Restore(Guid id, AdminProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new ModerateProductByAdminCommand(Actor, id, ProductAdminAction.Restore, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPost("products/{id:guid}/images"), Consumes("multipart/form-data"), EnableRateLimiting(MerchantRateLimits.Mutation)]
    [RequestSizeLimit(ImageStorageLimits.ProductMaxInputBytes + 8192), RequestFormLimits(MultipartBodyLengthLimit = ImageStorageLimits.ProductMaxInputBytes + 8192)]
    [ProducesResponseType<ProductDto>(200), ProducesResponseType<ProblemDetails>(413, "application/problem+json")]
    public async Task<IActionResult> Upload(Guid id, [FromForm] AdminProductImageForm value, CancellationToken cancellationToken)
    {
        if (value.File is null || value.File.Length is <= 0 or > ImageStorageLimits.ProductMaxInputBytes)
            return ApiProblems.AsObjectResult(ApiProblems.Create(HttpContext, 400));
        await using var stream = value.File.OpenReadStream();
        return (await sender.Send(new UploadProductImageByAdminCommand(Actor, id, value.RowVersion, stream, value.Reason), cancellationToken)).ToActionResult(HttpContext);
    }

    [HttpDelete("products/{id:guid}/images/{imageId:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> RemoveImage(Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new RemoveProductImageByAdminCommand(Actor, id, imageId, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPut("products/{id:guid}/images/{imageId:guid}/primary"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Primary(Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken) => (await sender.Send(new SelectPrimaryProductImageByAdminCommand(Actor, id, imageId, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("products/{id:guid}/images/{imageId:guid}/{variant}"), ProducesResponseType<FileContentResult>(200, "image/png")]
    public async Task<IActionResult> ReadImage(Guid id, Guid imageId, string variant, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAdminProductImageQuery(Actor, id, imageId, variant), cancellationToken);
        if (!result.IsSuccess)
            return result.ToActionResult(HttpContext);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(result.Value, "image/png");
    }
}
