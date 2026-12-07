using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Search.Features.Settings.UpdateSearchSettings;

public sealed class UpdateSearchSettingsHandler(ISearchSettingsService service) : IRequestHandler<UpdateSearchSettingsCommand, Result<SearchSettingsDto>>
{
    public Task<Result<SearchSettingsDto>> Handle(UpdateSearchSettingsCommand request, CancellationToken cancellationToken) =>
        service.UpdateAsync(request.ActorId, request.Value, cancellationToken);
}
