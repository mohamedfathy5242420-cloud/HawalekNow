using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.DeleteSynonym;

public sealed class DeleteSynonymHandler(ISynonymAdministration service) : IRequestHandler<DeleteSynonymCommand, Result>
{
    public Task<Result> Handle(
        DeleteSynonymCommand request,
        CancellationToken cancellationToken) =>
        service.DeleteAsync(
            request.Id,
            request.RowVersion,
            cancellationToken);
}
