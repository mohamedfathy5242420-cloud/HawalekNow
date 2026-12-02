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

public sealed class AdminProductImageForm
{
    [Required]
    public string RowVersion { get; set; } = "";

    [Required]
    public string Reason { get; set; } = "";

    [Required]
    public IFormFile? File { get; set; }
}
