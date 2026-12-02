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

public sealed class ProductImageForm
{
    [Required]
    public string RowVersion { get; set; } = "";

    [Required]
    public IFormFile? File { get; set; }
}
