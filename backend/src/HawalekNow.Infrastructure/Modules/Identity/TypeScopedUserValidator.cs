using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class TypeScopedUserValidator(HawalekDbContext context, IdentifierDigests digests)
    : IUserValidator<ApplicationUser>
{
    public async Task<IdentityResult> ValidateAsync(
        UserManager<ApplicationUser> manager,
        ApplicationUser user)
    {
        var name = user.UserName;
        var email = user.Email;
        if (!UsernameRules.IsValid(name) || !EmailRules.IsValid(email))
            return Invalid();
        var normalizedName = manager.NormalizeName(name);
        var normalizedEmail = manager.NormalizeEmail(email);
        var nameDigest = digests.Hash(user.AccountType, IdentifierKind.Username, normalizedName!);
        var emailDigest = digests.Hash(user.AccountType, IdentifierKind.Email, normalizedEmail!);
        if (await context.Set<ReservedIdentifier>().AnyAsync(value => value.AccountType == user.AccountType && ((value.Kind == IdentifierKind.Username && value.Digest == nameDigest) || (value.Kind == IdentifierKind.Email && value.Digest == emailDigest))))
            return Invalid();
        var exists = await context.Set<ApplicationUser>().AnyAsync(value => value.Id != user.Id && value.AccountType == user.AccountType && (value.NormalizedUserName == normalizedName || value.NormalizedEmail == normalizedEmail));
        return exists ? Invalid() : IdentityResult.Success;
    }

    // No submitted identity, provider details, or existence reason leaves the storage abstraction.
    private static IdentityResult Invalid() => IdentityResult.Failed(new IdentityError { Code = "InvalidAccount", Description = "Account details are invalid." });
}
