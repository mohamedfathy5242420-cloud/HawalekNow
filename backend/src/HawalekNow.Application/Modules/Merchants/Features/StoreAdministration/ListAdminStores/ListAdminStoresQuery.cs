using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ListAdminStores;

public sealed record ListAdminStoresQuery(
    Guid ActorId,
    int Page = 1,
    int PageSize = 25)
    : IRequest<Result<MerchantPage<AdminStoreDto>>>;
