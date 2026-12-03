using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ChangeAdminStoreLogo;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ListAdminBranches;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ListAdminStores;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ModerateStore;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStore;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStoreLogo;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadStoreAudit;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminBranch;
using HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminStore;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Storage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HawalekNow.Api.Modules.Merchants;

public sealed class AdminStoreLogoForm
{
    [Required]
    public string RowVersion { get; set; } = "";

    [Required]
    public IFormFile? File { get; set; }

    [Required]
    public string Reason { get; set; } = "";
}
