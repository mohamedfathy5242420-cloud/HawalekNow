using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Catalog.Features.Products.CreateProduct;
using HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProduct;
using HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProducts;
using HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProduct;
using HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProductPages;
using HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicStoreProducts;
using HawalekNow.Application.Modules.Catalog.Features.Products.PublishProduct;
using HawalekNow.Application.Modules.Catalog.Features.Products.RemoveProductListing;
using HawalekNow.Application.Modules.Catalog.Features.Products.SaveProductListing;
using HawalekNow.Application.Modules.Catalog.Features.Products.UpdateProduct;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Identity.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Catalog;

[ApiController, Route("merchants"), Tags("Merchant Products"), Authorize(Policy = IdentityPolicies.VerifiedMerchantSetup), RequestSizeLimit(65536)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(401, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(403, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(409, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class MerchantProductController(ISender sender) : ControllerBase
{
    private Guid Actor => Guid.ParseExact(User.FindFirstValue("sub")!, "N");
    [HttpGet("stores/{storeId:guid}/products"), ProducesResponseType<CatalogPage<ProductListItemDto>>(200)]
    public async Task<IActionResult> List(Guid storeId, CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        (await sender.Send(new GetOwnProductsQuery(Actor, storeId, page, pageSize), cancellationToken)).ToActionResult(HttpContext);
    [HttpPost("stores/{storeId:guid}/products"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Create(Guid storeId, ProductCreateWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new CreateProductCommand(Actor, storeId, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpGet("products/{id:guid}"), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Read(Guid id, CancellationToken cancellationToken) =>
        (await sender.Send(new GetOwnProductQuery(Actor, id), cancellationToken)).ToActionResult(HttpContext);
    [HttpPut("products/{id:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Update(Guid id, ProductUpdateWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new UpdateProductCommand(Actor, id, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPut("products/{id:guid}/listings/{branchId:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Listing(Guid id, Guid branchId, ProductListingWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new SaveProductListingCommand(Actor, id, branchId, value), cancellationToken)).ToActionResult(HttpContext);
    [HttpPost("products/{id:guid}/publish"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> Publish(Guid id, ProductVersionWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new PublishProductCommand(Actor, id, value.RowVersion), cancellationToken)).ToActionResult(HttpContext);
    [HttpDelete("products/{id:guid}/listings/{branchId:guid}"), EnableRateLimiting(MerchantRateLimits.Mutation), ProducesResponseType<ProductDto>(200)]
    public async Task<IActionResult> RemoveListing(Guid id, Guid branchId, ProductListingRemoveWrite value, CancellationToken cancellationToken) =>
        (await sender.Send(new RemoveProductListingCommand(Actor, id, branchId, value), cancellationToken)).ToActionResult(HttpContext);
}

[ApiController, Route("products"), Tags("Public Products"), AllowAnonymous, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class PublicProductController(ISender sender) : ControllerBase
{
    [HttpGet("{id:guid}"), ProducesResponseType<PublicProductDto>(200)]
    public async Task<IActionResult> Read(Guid id, CancellationToken cancellationToken) =>
        (await sender.Send(new GetPublicProductQuery(id), cancellationToken)).ToActionResult(HttpContext);

    // Product addresses for the site map. The page is large, so it shares the anonymous discovery quota.
    [HttpGet, EnableRateLimiting(SearchRateLimits.Discovery), ProducesResponseType<CatalogPage<PublicProductPageDto>>(200)]
    [ProducesResponseType<ProblemDetails>(400, "application/problem+json"), ProducesResponseType<ProblemDetails>(429, "application/problem+json")]
    public async Task<IActionResult> Pages(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 1000) =>
        (await sender.Send(new GetPublicProductPagesQuery(page, pageSize), cancellationToken)).ToActionResult(HttpContext);
}

[ApiController, Route("stores/{storeId:guid}/products"), Tags("Public Products"), AllowAnonymous, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[ProducesResponseType<ProblemDetails>(400, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(404, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(503, "application/problem+json")]
public sealed class PublicStoreProductController(ISender sender) : ControllerBase
{
    [HttpGet, ProducesResponseType<CatalogPage<PublicStoreProductDto>>(200)]
    public async Task<IActionResult> List(Guid storeId, CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        (await sender.Send(new GetPublicStoreProductsQuery(storeId, page, pageSize), cancellationToken)).ToActionResult(HttpContext);
}
