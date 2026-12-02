using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.DeleteSynonym;

public sealed record DeleteSynonymCommand(Guid Id, string RowVersion) : IRequest<Result>;
