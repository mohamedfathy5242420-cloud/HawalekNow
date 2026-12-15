namespace HawalekNow.Application.Modules.Identity.Models;

public sealed record AccountOperationalCount(string AccountType, string AccessStatus, bool EmailConfirmed, long Count);
