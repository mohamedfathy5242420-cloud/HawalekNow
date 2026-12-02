using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetPublicStore;

public sealed record GetPublicStoreQuery(Guid Id) : IRequest<Result<PublicStoreDto>>;
