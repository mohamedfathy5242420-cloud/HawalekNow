using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetPublicStorePages;

public sealed record GetPublicStorePagesQuery(int Page = 1, int PageSize = 1000)
    : IRequest<Result<MerchantPage<PublicStorePageDto>>>;
