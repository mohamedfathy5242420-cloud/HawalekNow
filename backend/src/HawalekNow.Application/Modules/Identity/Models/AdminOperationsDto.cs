using HawalekNow.Application.Shared.Operations.Models;

namespace HawalekNow.Application.Modules.Identity.Models;

public sealed record AdminOperationsDto(IReadOnlyList<AccountOperationalCount> Accounts,
    IReadOnlyDictionary<string, long> Reports, IReadOnlyDictionary<string, long> Messages,
    JobOperationalCounts Jobs, DateTimeOffset AsOf);
