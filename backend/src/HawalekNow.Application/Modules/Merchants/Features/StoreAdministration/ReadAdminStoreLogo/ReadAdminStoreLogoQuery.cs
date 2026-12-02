using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ReadAdminStoreLogo;

public sealed record ReadAdminStoreLogoQuery(Guid ActorId, Guid Id) : IRequest<Result<byte[]>>;
