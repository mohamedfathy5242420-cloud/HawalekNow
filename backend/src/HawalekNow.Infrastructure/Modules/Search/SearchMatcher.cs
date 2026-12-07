using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchMatcher(HawalekDbContext context)
{
    public async Task<IQueryable<SearchMatch>> MatchAsync(string? query, CancellationToken cancellationToken)
    {
        if (!SearchExpression.Valid(query))
            throw new ArgumentException("Invalid search text.", nameof(query));
        var normalized = SearchText.Normalize(query);
        if (normalized.Length == 0)
            return context.Set<SearchDocument>().AsNoTracking().Select(value => new SearchMatch { SourceId = value.SourceId, Kind = value.Kind, Score = 0 });
        var terms = await (from term in context.Set<SynonymTerm>().AsNoTracking()
                           join synonymGroup in context.Set<SynonymGroup>().AsNoTracking() on term.GroupId equals synonymGroup.Id
                           where synonymGroup.IsActive
                           select new { term.GroupId, term.Original }).ToArrayAsync(cancellationToken);
        var groups = terms.Where(value => SearchText.Normalize(value.Original) == normalized).Select(value => value.GroupId).ToHashSet();
        var synonyms = terms.Where(value => groups.Contains(value.GroupId)).Select(value => value.Original).Distinct().ToArray();
        if (synonyms.Length > 500)
            throw new ArgumentException("Normalized synonym expansion exceeds the query complexity limit.", nameof(query));
        // Administrative membership is unique before normalization. If normalization makes
        // several groups equivalent, include all terms by querying bounded chunks separately.
        var expressions = synonyms.Chunk(100).SelectMany(chunk => SearchExpression.Build(query, chunk)).Distinct().ToArray();
        if (expressions.Length == 0)
            expressions = SearchExpression.Build(query, []).ToArray();
        IQueryable<SearchRank>? ranks = null;
        foreach (var expression in expressions)
        {
            var part = context.Database.SqlQuery<SearchRank>($"""
                SELECT COALESCE(n.[KEY],b.[KEY]) AS DocumentId,
                       CASE WHEN n.[RANK] IS NULL THEN 0 ELSE 1000000+n.[RANK]*4 END+COALESCE(b.[RANK],0) AS Score
                FROM CONTAINSTABLE(search.Documents,NameText,{expression},LANGUAGE 0) n
                FULL OUTER JOIN CONTAINSTABLE(search.Documents,SearchText,{expression},LANGUAGE 0) b ON b.[KEY]=n.[KEY]
                """);
            ranks = ranks is null ? part : ranks.Concat(part);
        }
        var best = ranks!.GroupBy(value => value.DocumentId).Select(group => new { DocumentId = group.Key, Score = group.Max(value => value.Score) });
        return from document in context.Set<SearchDocument>().AsNoTracking()
               join rank in best on document.Id equals rank.DocumentId
               select new SearchMatch { SourceId = document.SourceId, Kind = document.Kind, Score = rank.Score };
    }
}
