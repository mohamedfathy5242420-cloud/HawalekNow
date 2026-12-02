using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Features.Stores.ChangeStoreLogo;
using HawalekNow.Application.Modules.Merchants.Features.Stores.CreateStore;
using HawalekNow.Application.Modules.Merchants.Features.Stores.GetOwnStore;
using HawalekNow.Application.Modules.Merchants.Features.Stores.GetPublicStore;
using HawalekNow.Application.Modules.Merchants.Features.Stores.GetStoreLogo;
using HawalekNow.Application.Modules.Merchants.Features.Stores.UpdateStore;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Storage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Merchants;

public sealed class StoreLogoForm
{
    [Required]
    public string RowVersion { get; set; } = "";

    [Required]
    public IFormFile? File { get; set; }
}
