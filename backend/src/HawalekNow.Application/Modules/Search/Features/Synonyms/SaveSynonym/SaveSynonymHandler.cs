using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.SaveSynonym;

public sealed class SaveSynonymHandler(ISynonymAdministration service)
    : IRequestHandler<SaveSynonymCommand, Result<SynonymDto>>
{
    public Task<Result<SynonymDto>> Handle(
        SaveSynonymCommand request,
        CancellationToken cancellationToken) =>
        service.SaveAsync(
            request.Id,
            request.Value,
            cancellationToken);
}
