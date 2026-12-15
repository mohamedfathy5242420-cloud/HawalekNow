namespace HawalekNow.Application.Shared.Operations.Models;

public sealed record OutboxOperationalPage(IReadOnlyList<OutboxOperationalDto> Items, int Page, int PageSize, long Total);
