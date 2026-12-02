using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.Synonyms;

public sealed record SynonymsQuery(int Page = 1, int PageSize = 30) : IRequest<Result<SynonymPage>>;
