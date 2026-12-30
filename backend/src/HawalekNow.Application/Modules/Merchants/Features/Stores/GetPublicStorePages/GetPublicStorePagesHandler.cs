using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.GetPublicStorePages;

public sealed class GetPublicStorePagesHandler(IPublicStoreDirectory directory)
    : IRequestHandler<GetPublicStorePagesQuery, Result<MerchantPage<PublicStorePageDto>>>
{
    public Task<Result<MerchantPage<PublicStorePageDto>>> Handle(
        GetPublicStorePagesQuery request,
        CancellationToken cancellationToken) =>
        directory.PagesAsync(request.Page, request.PageSize, cancellationToken);
}
