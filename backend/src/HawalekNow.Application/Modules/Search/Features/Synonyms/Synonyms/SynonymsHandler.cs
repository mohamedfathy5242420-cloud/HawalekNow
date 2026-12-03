using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.Synonyms;

public sealed class SynonymsHandler(ISynonymAdministration service)
    : IRequestHandler<SynonymsQuery, Result<SynonymPage>>
{
    public Task<Result<SynonymPage>> Handle(
        SynonymsQuery request,
        CancellationToken cancellationToken) =>
        service.ListAsync(
            request.Page,
            request.PageSize,
            cancellationToken);
}
