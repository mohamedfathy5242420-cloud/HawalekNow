using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.ChangeStoreLogo;

public sealed record ChangeStoreLogoCommand(
    Guid ActorId,
    Guid Id,
    string RowVersion,
    Stream? Content)
    : IRequest<Result<StoreDto>>;
