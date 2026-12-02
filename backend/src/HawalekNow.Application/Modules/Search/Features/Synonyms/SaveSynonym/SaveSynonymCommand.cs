using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.SaveSynonym;

public sealed record SaveSynonymCommand(Guid? Id, SynonymWrite Value) : IRequest<Result<SynonymDto>>;
