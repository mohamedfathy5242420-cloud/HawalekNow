namespace HawalekNow.Domain.Modules.Search;

public static class SearchExpression
{
    public static bool Valid(string? query)
    {
        if (query is null || string.IsNullOrWhiteSpace(query))
            return true;
        if (query.Length > 160 || query.Any(char.IsControl))
            return false;
        var words = SearchText.Normalize(query).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length is >= 1 and <= 12 && words.All(value => value.Length <= 40);
    }

    public static IReadOnlyList<string> Build(string? query, IEnumerable<string> synonyms)
    {
        if (!Valid(query))
            throw new ArgumentException("Search input exceeds supported bounds.", nameof(query));
        var normalized = SearchText.Normalize(query);
        if (normalized.Length == 0)
            return [];
        // Every operator and delimiter is generated here. User punctuation and FTS syntax
        // become ordinary letter/digit tokens; no wildcard or raw search expression survives.
        var alternatives = new List<string> { string.Join(" AND ", normalized.Split(' ').Select(value => "\"" + value + "\"")) };
        alternatives.AddRange(synonyms.Select(SearchText.Normalize).Where(value => value.Length > 0).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).Select(value => "\"" + value + "\""));
        if (alternatives.Count > 101 || alternatives.Any(value => value.Length > 1000))
            throw new ArgumentException("Synonym expansion exceeds supported bounds.", nameof(synonyms));
        var chunks = new List<string>();
        var current = new List<string>();
        var length = 0;
        foreach (var alternative in alternatives.Distinct(StringComparer.Ordinal))
        {
            if (length + alternative.Length + 8 > 3500 && current.Count > 0)
            {
                chunks.Add(string.Join(" OR ", current.Select(value => "(" + value + ")")));
                current.Clear();
                length = 0;
            }
            current.Add(alternative);
            length += alternative.Length + 8;
        }
        if (current.Count > 0)
            chunks.Add(string.Join(" OR ", current.Select(value => "(" + value + ")")));
        return chunks;
    }
}
