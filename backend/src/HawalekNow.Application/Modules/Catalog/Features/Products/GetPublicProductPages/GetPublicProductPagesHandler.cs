using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProductPages;

public sealed class GetPublicProductPagesHandler(IPublicProductDirectory directory)
    : IRequestHandler<GetPublicProductPagesQuery, Result<CatalogPage<PublicProductPageDto>>>
{
    public Task<Result<CatalogPage<PublicProductPageDto>>> Handle(
        GetPublicProductPagesQuery request,
        CancellationToken cancellationToken) =>
        directory.PagesAsync(request.Page, request.PageSize, cancellationToken);
}
