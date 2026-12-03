using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.DeleteCategory;

public sealed record DeleteCategoryCommand(Guid Id, string RowVersion) : IRequest<Result>;
