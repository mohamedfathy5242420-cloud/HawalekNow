namespace HawalekNow.Domain.Modules.Search;

public sealed class SearchDocument
{
    public long Id { get; private set; }
    public Guid SourceId { get; private set; }
    public string Kind { get; private set; } = "";
    public string NameText { get; private set; } = "";
    public string SearchText { get; private set; } = "";

    private SearchDocument()
    {
    }

    public static SearchDocument Create(Guid sourceId, string kind, string name, string text)
    {
        if (sourceId == Guid.Empty || kind is not ("Product" or "Store" or "Category"))
            throw new ArgumentException("A search source and supported kind are required.");
        var result = new SearchDocument { SourceId = sourceId, Kind = kind };
        result.Update(name, text);
        return result;
    }

    public void Update(string name, string text)
    {
        NameText = name;
        SearchText = text;
    }
}
