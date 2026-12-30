using System.Collections.Immutable;
using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class PublicProductDirectory(
    ICatalogSearchSource catalog,
    IMerchantSearchSource merchants,
    IStoreContentAccess stores) : IPublicProductDirectory
{
    public async Task<Result<CatalogPage<PublicStoreProductDto>>> StoreAsync(Guid storeId, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (storeId == Guid.Empty || !ValidPage(page, pageSize, 50))
            return Result<CatalogPage<PublicStoreProductDto>>.Failure(new(ErrorKind.Validation));
        if (await stores.PublicAsync(storeId, [], cancellationToken) is null)
            return Result<CatalogPage<PublicStoreProductDto>>.Failure(new(ErrorKind.NotFound));
        var products = await ProductsAsync(cancellationToken);
        var rows = await products.Where(value => value.StoreId == storeId)
            .OrderByDescending(value => value.LastUpdatedAt).ThenBy(value => value.Id)
            .Skip((page - 1) * pageSize).Take(pageSize + 1)
            .Select(value => new
            {
                value.Id,
                value.CategoryId,
                value.Name,
                value.PrimaryImageId,
                value.LastUpdatedAt,
                Listings = catalog.Listings.Where(listing => listing.ProductId == value.Id).OrderBy(listing => listing.BranchId).ToList()
            }).ToListAsync(cancellationToken);
        var items = rows.Take(pageSize).Select(value => new PublicStoreProductDto(
            value.Id,
            value.CategoryId,
            value.Name,
            value.PrimaryImageId,
            value.LastUpdatedAt,
            value.Listings.Select(listing => new PublicProductListingDto(
                listing.BranchId,
                listing.Price,
                ((ProductAvailability)listing.Availability).ToString(),
                listing.LastUpdatedAt)).ToImmutableArray())).ToImmutableArray();
        return Result<CatalogPage<PublicStoreProductDto>>.Success(new(items, page, pageSize, rows.Count > pageSize));
    }

    public async Task<Result<CatalogPage<PublicProductPageDto>>> PagesAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        if (!ValidPage(page, pageSize, 1000))
            return Result<CatalogPage<PublicProductPageDto>>.Failure(new(ErrorKind.Validation));
        var products = await ProductsAsync(cancellationToken);
        var rows = await products.OrderBy(value => value.Id)
            .Skip((page - 1) * pageSize).Take(pageSize + 1)
            .Select(value => new { value.Id, value.LastUpdatedAt }).ToListAsync(cancellationToken);
        var items = rows.Take(pageSize).Select(value => new PublicProductPageDto(value.Id, value.LastUpdatedAt)).ToImmutableArray();
        return Result<CatalogPage<PublicProductPageDto>>.Success(new(items, page, pageSize, rows.Count > pageSize));
    }

    // Matches the public product read: a live store and activity path, and every
    // listing on a public branch of that store. Otherwise a listed link returns 404.
    private async Task<IQueryable<CatalogSearchProduct>> ProductsAsync(CancellationToken cancellationToken)
    {
        var categories = await catalog.CategoriesAsync(cancellationToken);
        var categoryIds = categories.Where(value => value.Eligible).Select(value => value.Id).ToArray();
        var places = merchants.Places(null, null);
        return catalog.Products.Where(product => categoryIds.Contains(product.CategoryId) &&
            places.Any(place => place.StoreId == product.StoreId && place.ActivityId == product.ActivityId) &&
            !catalog.Listings.Any(listing => listing.ProductId == product.Id &&
                !places.Any(place => place.StoreId == product.StoreId && place.BranchId == listing.BranchId)));
    }

    private static bool ValidPage(int page, int pageSize, int maximum) => page is >= 1 and <= 100000 && pageSize >= 1 && pageSize <= maximum;
}
