using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Validation;

public static class AccountTypeInput
{
    public static bool IsValid(string? value) =>
        Enum.TryParse<AccountType>(
            value,
            true,
            out var parsed)
        && Enum.IsDefined(parsed);
}
