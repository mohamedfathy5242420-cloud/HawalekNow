using System.Collections.Immutable;
using FluentValidation;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog;

public sealed record ProductCreateWrite(string Name, string Details, string? Notes = null, Guid? CategoryId = null);
public sealed record ProductUpdateWrite(string RowVersion, string Name, string Details, string? Notes = null, Guid? CategoryId = null);
public sealed record ProductListingWrite(string ProductRowVersion, decimal? Price, string Availability, string? ListingRowVersion = null);
public sealed record ProductVersionWrite(string RowVersion);
public sealed record ProductListingRemoveWrite(string ProductRowVersion, string ListingRowVersion);
public sealed record ProductListingDto(Guid Id, Guid BranchId, decimal Price, string Availability, DateTimeOffset LastUpdatedAt, string RowVersion);
public sealed record ProductImageDto(Guid Id, int Position, bool IsPrimary, int Width, int Height);
public sealed record ProductDto(Guid Id, Guid StoreId, Guid? CategoryId, string Name, string Details, string? Notes, string Status,
    DateTimeOffset CreatedAt, DateTimeOffset LastUpdatedAt, string RowVersion, ImmutableArray<ProductImageDto> Images, ImmutableArray<ProductListingDto> Listings,
    DateTimeOffset? DeletedAt = null, DateTimeOffset? PurgeAt = null, bool IsHidden = false, string? HiddenReason = null);
public sealed record PublicProductListingDto(Guid BranchId, decimal Price, string Availability, DateTimeOffset LastUpdatedAt);
public sealed record PublicProductDto(Guid Id, Guid StoreId, Guid CategoryId, string Name, string Details, string? Notes, DateTimeOffset LastUpdatedAt,
    ImmutableArray<ProductImageDto> Images, ImmutableArray<PublicProductListingDto> Listings);

public interface IProductService
{
    Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, ProductCreateWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, ProductUpdateWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> OwnAsync(Guid actorId, Guid id, CancellationToken cancellationToken);
    Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> PublishAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken);
    Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, ProductListingRemoveWrite value, CancellationToken cancellationToken);
    Task<Result<PublicProductDto>> PublicAsync(Guid id, CancellationToken cancellationToken);
}
public sealed record CreateProductCommand(Guid ActorId, Guid StoreId, ProductCreateWrite Value) : IRequest<Result<ProductDto>>;
public sealed record UpdateProductCommand(Guid ActorId, Guid Id, ProductUpdateWrite Value) : IRequest<Result<ProductDto>>;
public sealed record GetOwnProductQuery(Guid ActorId, Guid Id) : IRequest<Result<ProductDto>>;
public sealed record SaveProductListingCommand(Guid ActorId, Guid Id, Guid BranchId, ProductListingWrite Value) : IRequest<Result<ProductDto>>;
public sealed record PublishProductCommand(Guid ActorId, Guid Id, string RowVersion) : IRequest<Result<ProductDto>>;
public sealed record RemoveProductListingCommand(Guid ActorId, Guid Id, Guid BranchId, ProductListingRemoveWrite Value) : IRequest<Result<ProductDto>>;
public sealed record GetPublicProductQuery(Guid Id) : IRequest<Result<PublicProductDto>>;

public sealed class CreateProductHandler(IProductService service) : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken) => service.CreateAsync(request.ActorId, request.StoreId, request.Value, cancellationToken);
}
public sealed class UpdateProductHandler(IProductService service) : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken) => service.UpdateAsync(request.ActorId, request.Id, request.Value, cancellationToken);
}
public sealed class GetOwnProductHandler(IProductService service) : IRequestHandler<GetOwnProductQuery, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(GetOwnProductQuery request, CancellationToken cancellationToken) => service.OwnAsync(request.ActorId, request.Id, cancellationToken);
}
public sealed class SaveProductListingHandler(IProductService service) : IRequestHandler<SaveProductListingCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(SaveProductListingCommand request, CancellationToken cancellationToken) => service.SaveListingAsync(request.ActorId, request.Id, request.BranchId, request.Value, cancellationToken);
}
public sealed class PublishProductHandler(IProductService service) : IRequestHandler<PublishProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(PublishProductCommand request, CancellationToken cancellationToken) => service.PublishAsync(request.ActorId, request.Id, request.RowVersion, cancellationToken);
}
public sealed class RemoveProductListingHandler(IProductService service) : IRequestHandler<RemoveProductListingCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(RemoveProductListingCommand request, CancellationToken cancellationToken) => service.RemoveListingAsync(request.ActorId, request.Id, request.BranchId, request.Value, cancellationToken);
}
public sealed class GetPublicProductHandler(IProductService service) : IRequestHandler<GetPublicProductQuery, Result<PublicProductDto>>
{
    public Task<Result<PublicProductDto>> Handle(GetPublicProductQuery request, CancellationToken cancellationToken) => service.PublicAsync(request.Id, cancellationToken);
}

public static class ProductInput
{
    public static bool Version(string? value)
    {
        if (value is null || value.Length != 12) return false;
        Span<byte> bytes = stackalloc byte[8];
        return Convert.TryFromBase64String(value, bytes, out var count) && count == 8 && Convert.ToBase64String(bytes) == value;
    }
    public static bool Text(string? name, string? details, string? notes, Guid? categoryId) => categoryId != Guid.Empty && ProductText.TryCreate(name, details, notes, out _);
    public static bool Availability(string? value) => Enum.GetNames<ProductAvailability>().Any(name => name.Equals(value, StringComparison.OrdinalIgnoreCase));
    public static bool Listing(ProductListingWrite? value) => value is not null && Version(value.ProductRowVersion) && (value.ListingRowVersion is null || Version(value.ListingRowVersion)) &&
        value.Price is >= 0 and <= 9999999999999999.99m && decimal.Round(value.Price.Value, 2) == value.Price.Value && Availability(value.Availability);
}
public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null && ProductInput.Text(value.Name, value.Details, value.Notes, value.CategoryId));
    }
}
public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null && ProductInput.Version(value.RowVersion) && ProductInput.Text(value.Name, value.Details, value.Notes, value.CategoryId));
    }
}
public sealed class GetOwnProductValidator : AbstractValidator<GetOwnProductQuery>
{
    public GetOwnProductValidator() { RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); }
}
public sealed class SaveProductListingValidator : AbstractValidator<SaveProductListingCommand>
{
    public SaveProductListingValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.BranchId).NotEmpty();
        RuleFor(value => value.Value).Must(ProductInput.Listing);
    }
}
public sealed class PublishProductValidator : AbstractValidator<PublishProductCommand>
{
    public PublishProductValidator() { RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.RowVersion).Must(ProductInput.Version); }
}
public sealed class RemoveProductListingValidator : AbstractValidator<RemoveProductListingCommand>
{
    public RemoveProductListingValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.BranchId).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null && ProductInput.Version(value.ProductRowVersion) && ProductInput.Version(value.ListingRowVersion));
    }
}
public sealed class GetPublicProductValidator : AbstractValidator<GetPublicProductQuery>
{
    public GetPublicProductValidator() => RuleFor(value => value.Id).NotEmpty();
}
