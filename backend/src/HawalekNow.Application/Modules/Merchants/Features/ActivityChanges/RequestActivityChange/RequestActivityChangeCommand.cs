using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.RequestActivityChange;

public sealed record RequestActivityChangeCommand(
    Guid ActorId,
    Guid StoreId,
    ActivityChangeWrite Value)
    : IRequest<Result<ActivityChangeDto>>;
