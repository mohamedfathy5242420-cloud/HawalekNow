namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchMatch
{
    public Guid SourceId { get; set; }
    public string Kind { get; set; } = "";
    public int Score { get; set; }
}
