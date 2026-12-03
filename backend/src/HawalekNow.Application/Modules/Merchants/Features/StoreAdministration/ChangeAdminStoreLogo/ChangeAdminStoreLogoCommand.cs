using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ChangeAdminStoreLogo;

public sealed record ChangeAdminStoreLogoCommand(
    Guid ActorId,
    Guid Id,
    string RowVersion,
    Stream? Content,
    string Reason)
    : IRequest<Result<StoreDto>>;
