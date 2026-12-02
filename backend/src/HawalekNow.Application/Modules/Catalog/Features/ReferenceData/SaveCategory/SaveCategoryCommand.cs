using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.ReferenceData.SaveCategory;

public sealed record SaveCategoryCommand(Guid? Id, CategoryWrite Value) : IRequest<Result<CategoryAdminDto>>;
