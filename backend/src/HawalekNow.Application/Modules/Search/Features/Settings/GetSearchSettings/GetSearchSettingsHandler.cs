using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Settings.GetSearchSettings;

public sealed class GetSearchSettingsHandler(ISearchSettingsService service) : IRequestHandler<GetSearchSettingsQuery, Result<SearchSettingsDto>>
{
    public Task<Result<SearchSettingsDto>> Handle(GetSearchSettingsQuery request, CancellationToken cancellationToken) =>
        service.GetAsync(request.ActorId, cancellationToken);
}
