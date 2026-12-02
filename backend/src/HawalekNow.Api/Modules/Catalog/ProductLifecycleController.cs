using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.DeleteProduct;
using HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.GetProductTrash;
using HawalekNow.Application.Modules.Catalog.Features.ProductLifecycle.RestoreProduct;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Identity.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Catalog;

[ApiController, Route("merchants"), Tags("Merchant Product Trash"), Authorize(Policy = IdentityPolicies.VerifiedMerchantSetup), RequestSizeLimit(8192)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class ProductLifecycleController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");
    [HttpDelete("products/{id:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Delete(Guid id, ProductVersionWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new DeleteProductCommand(Actor, id, value.RowVersion), cancellationToken)).ToActionResult(HttpContext);
    [HttpPost("products/{id:guid}/restore"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Restore(Guid id, ProductVersionWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new RestoreProductCommand(Actor, id, value.RowVersion), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("stores/{storeId:guid}/products/trash"), ProducesResponseType<CatalogPage<ProductTrashDto>>(200)]
    public async Task<IActionResult> Trash(Guid storeId, CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        (await sender.Send(new GetProductTrashQuery(Actor, storeId, page, pageSize), cancellationToken)).ToActionResult(HttpContext);
}
