using System.Net;
using System.Net.Http.Json;
using HawalekNow.Api.Modules.Identity;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.IntegrationTests.Fixtures.AccountSecurity;

internal sealed class RejectAfterRemoval(HawalekDbContext context, RemovalObservation observation) : IPasswordValidator<ApplicationUser>
{
    public async Task<IdentityResult> ValidateAsync(UserManager<ApplicationUser> manager, ApplicationUser user, string? password)
    {
        observation.NullHash = await context.Set<ApplicationUser>().AsNoTracking().AnyAsync(value => value.Id == user.Id && value.PasswordHash == null);
        observation.ConsumedChallenge = await context.Set<OtpChallenge>().AnyAsync(value => value.UserId == user.Id && value.Purpose == OtpPurpose.PasswordReset && value.ConsumedAt != null);
        return IdentityResult.Failed(new IdentityError { Code = "test", Description = "test-only-failure-secret" });
    }
}
