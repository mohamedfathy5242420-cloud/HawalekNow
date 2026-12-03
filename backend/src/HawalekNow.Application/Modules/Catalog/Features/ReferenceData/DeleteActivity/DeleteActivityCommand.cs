using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.DeleteActivity;

public sealed record DeleteActivityCommand(Guid Id, string RowVersion) : IRequest<Result>;
