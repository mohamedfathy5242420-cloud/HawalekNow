using HawalekNow.Domain.Modules.Identity;
using Microsoft.AspNetCore.Identity;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class AccountPasswordValidator : IPasswordValidator<ApplicationUser>
{
    public Task<IdentityResult> ValidateAsync(
        UserManager<ApplicationUser> manager,
        ApplicationUser user,
        string? password) =>
        Task.FromResult(PasswordRules.IsAcceptable(password)
            ? IdentityResult.Success
            : IdentityResult.Failed(new IdentityError
            {
                Code = "InvalidPassword",
                Description = "The password does not satisfy the password policy."
            }));
}
