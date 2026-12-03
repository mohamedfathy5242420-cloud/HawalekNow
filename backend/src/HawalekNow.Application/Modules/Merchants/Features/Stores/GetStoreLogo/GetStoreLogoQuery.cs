using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetStoreLogo;

public sealed record GetStoreLogoQuery(Guid? ActorId, Guid Id) : IRequest<Result<byte[]>>;
