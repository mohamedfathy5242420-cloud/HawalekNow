using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.SaveActivity;

public sealed record SaveActivityCommand(Guid? Id, ActivityWrite Value) : IRequest<Result<ActivityAdminDto>>;
