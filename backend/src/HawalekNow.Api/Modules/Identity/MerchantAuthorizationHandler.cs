using System.Security.Claims;
using HawalekNow.Application.Modules.Merchants.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace HawalekNow.Api.Modules.Identity;

public sealed class MerchantAuthorizationHandler(IMerchantAccounts merchants)
    : AuthorizationHandler<MerchantRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MerchantRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true || context.User.FindFirstValue("account_type") != "Merchant" || context.User.FindFirstValue("email_confirmed") != "true" || !Guid.TryParseExact(
            context.User.FindFirstValue("sub"),
            "N",
            out var owner))
            return;
        var account = await merchants.FindByOwnerAsync(
            owner,
            context.Resource is HttpContext http ? http.RequestAborted : CancellationToken.None);
        if (account is not null
            && !account.IsSuspended
            && (requirement.ApprovedOnly ? account.IsApproved : account.CanPrepareAccount))
            context.Succeed(requirement);
    }
}
