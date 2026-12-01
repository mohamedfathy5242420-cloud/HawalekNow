using FluentValidation;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog;

public enum ProductAdminAction { Hide = 1, Publish = 2, Delete = 3, Restore = 4 }
public sealed record AdminProductCreateWrite(ProductCreateWrite Details, string Reason);
public sealed record AdminProductUpdateWrite(ProductUpdateWrite Details, string Reason);
public sealed record AdminProductListingWrite(ProductListingWrite Details, string Reason);
public sealed record AdminProductListingRemoveWrite(ProductListingRemoveWrite Details, string Reason);
public sealed record AdminProductVersionWrite(string RowVersion, string Reason);
public sealed record ProductAuditDto(Guid Id, Guid ActorId, string Operation, Guid TargetId, string? Reason, DateTimeOffset OccurredAt, string? PreviousState, string? CurrentState);

public interface IProductAdministration
{
    Task<Result<ProductDto>> CreateAsync(Guid actorId, Guid storeId, AdminProductCreateWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> UpdateAsync(Guid actorId, Guid id, AdminProductUpdateWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> SaveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> RemoveListingAsync(Guid actorId, Guid id, Guid branchId, AdminProductListingRemoveWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> ModerateAsync(Guid actorId, Guid id, ProductAdminAction action, AdminProductVersionWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> UploadImageAsync(Guid actorId, Guid id, string rowVersion, Stream input, string reason, CancellationToken cancellationToken);
    Task<Result<ProductDto>> RemoveImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> SelectPrimaryImageAsync(Guid actorId, Guid id, Guid imageId, AdminProductVersionWrite value, CancellationToken cancellationToken);
    Task<Result<ProductDto>> ReadAsync(Guid actorId, Guid id, CancellationToken cancellationToken);
    Task<Result<CatalogPage<ProductDto>>> ListAsync(Guid actorId, Guid storeId, bool? trash, int page, int pageSize, CancellationToken cancellationToken);
    Task<Result<CatalogPage<ProductAuditDto>>> AuditAsync(Guid actorId, Guid id, int page, int pageSize, CancellationToken cancellationToken);
    Task<Result<byte[]>> ReadImageAsync(Guid actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken);
}

public static class AdminProductInput
{
    public static bool Create(AdminProductCreateWrite? value) => value is not null && Product.AdminReason(value.Reason) && value.Details is { } details && ProductInput.Text(details.Name, details.Details, details.Notes, details.CategoryId);
    public static bool Update(AdminProductUpdateWrite? value) => value is not null && Product.AdminReason(value.Reason) && value.Details is { } details && ProductInput.Version(details.RowVersion) && ProductInput.Text(details.Name, details.Details, details.Notes, details.CategoryId);
    public static bool Listing(AdminProductListingWrite? value) => value is not null && Product.AdminReason(value.Reason) && ProductInput.Listing(value.Details);
    public static bool RemoveListing(AdminProductListingRemoveWrite? value) => value is not null && Product.AdminReason(value.Reason) && value.Details is { } details && ProductInput.Version(details.ProductRowVersion) && ProductInput.Version(details.ListingRowVersion);
    public static bool Version(AdminProductVersionWrite? value) => value is not null && ProductInput.Version(value.RowVersion) && Product.AdminReason(value.Reason);
    public static bool Page(int page, int pageSize) => page is >= 1 and <= 100000 && pageSize is >= 1 and <= 50;
}

public sealed record CreateProductByAdminCommand(Guid ActorId, Guid StoreId, AdminProductCreateWrite Value) : IRequest<Result<ProductDto>>;
public sealed class CreateProductByAdminCommandHandler(IProductAdministration service) : IRequestHandler<CreateProductByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(CreateProductByAdminCommand request, CancellationToken cancellationToken) => service.CreateAsync(request.ActorId, request.StoreId, request.Value, cancellationToken);
}
public sealed class CreateProductByAdminCommandValidator : AbstractValidator<CreateProductByAdminCommand>
{
    public CreateProductByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.StoreId != Guid.Empty && AdminProductInput.Create(value.Value));
}

public sealed record UpdateProductByAdminCommand(Guid ActorId, Guid Id, AdminProductUpdateWrite Value) : IRequest<Result<ProductDto>>;
public sealed class UpdateProductByAdminCommandHandler(IProductAdministration service) : IRequestHandler<UpdateProductByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(UpdateProductByAdminCommand request, CancellationToken cancellationToken) => service.UpdateAsync(request.ActorId, request.Id, request.Value, cancellationToken);
}
public sealed class UpdateProductByAdminCommandValidator : AbstractValidator<UpdateProductByAdminCommand>
{
    public UpdateProductByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && AdminProductInput.Update(value.Value));
}

public sealed record SaveProductListingByAdminCommand(Guid ActorId, Guid Id, Guid BranchId, AdminProductListingWrite Value) : IRequest<Result<ProductDto>>;
public sealed class SaveProductListingByAdminCommandHandler(IProductAdministration service) : IRequestHandler<SaveProductListingByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(SaveProductListingByAdminCommand request, CancellationToken cancellationToken) => service.SaveListingAsync(request.ActorId, request.Id, request.BranchId, request.Value, cancellationToken);
}
public sealed class SaveProductListingByAdminCommandValidator : AbstractValidator<SaveProductListingByAdminCommand>
{
    public SaveProductListingByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && value.BranchId != Guid.Empty && AdminProductInput.Listing(value.Value));
}

public sealed record RemoveProductListingByAdminCommand(Guid ActorId, Guid Id, Guid BranchId, AdminProductListingRemoveWrite Value) : IRequest<Result<ProductDto>>;
public sealed class RemoveProductListingByAdminCommandHandler(IProductAdministration service) : IRequestHandler<RemoveProductListingByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(RemoveProductListingByAdminCommand request, CancellationToken cancellationToken) => service.RemoveListingAsync(request.ActorId, request.Id, request.BranchId, request.Value, cancellationToken);
}
public sealed class RemoveProductListingByAdminCommandValidator : AbstractValidator<RemoveProductListingByAdminCommand>
{
    public RemoveProductListingByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && value.BranchId != Guid.Empty && AdminProductInput.RemoveListing(value.Value));
}

public sealed record ModerateProductByAdminCommand(Guid ActorId, Guid Id, ProductAdminAction Action, AdminProductVersionWrite Value) : IRequest<Result<ProductDto>>;
public sealed class ModerateProductByAdminCommandHandler(IProductAdministration service) : IRequestHandler<ModerateProductByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(ModerateProductByAdminCommand request, CancellationToken cancellationToken) => service.ModerateAsync(request.ActorId, request.Id, request.Action, request.Value, cancellationToken);
}
public sealed class ModerateProductByAdminCommandValidator : AbstractValidator<ModerateProductByAdminCommand>
{
    public ModerateProductByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && Enum.IsDefined(value.Action) && AdminProductInput.Version(value.Value));
}

public sealed record UploadProductImageByAdminCommand(Guid ActorId, Guid Id, string RowVersion, Stream Input, string Reason) : IRequest<Result<ProductDto>>;
public sealed class UploadProductImageByAdminCommandHandler(IProductAdministration service) : IRequestHandler<UploadProductImageByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(UploadProductImageByAdminCommand request, CancellationToken cancellationToken) => service.UploadImageAsync(request.ActorId, request.Id, request.RowVersion, request.Input, request.Reason, cancellationToken);
}
public sealed class UploadProductImageByAdminCommandValidator : AbstractValidator<UploadProductImageByAdminCommand>
{
    public UploadProductImageByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && ProductInput.Version(value.RowVersion) && value.Input is { CanRead: true } && Product.AdminReason(value.Reason));
}

public sealed record RemoveProductImageByAdminCommand(Guid ActorId, Guid Id, Guid ImageId, AdminProductVersionWrite Value) : IRequest<Result<ProductDto>>;
public sealed class RemoveProductImageByAdminCommandHandler(IProductAdministration service) : IRequestHandler<RemoveProductImageByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(RemoveProductImageByAdminCommand request, CancellationToken cancellationToken) => service.RemoveImageAsync(request.ActorId, request.Id, request.ImageId, request.Value, cancellationToken);
}
public sealed class RemoveProductImageByAdminCommandValidator : AbstractValidator<RemoveProductImageByAdminCommand>
{
    public RemoveProductImageByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && value.ImageId != Guid.Empty && AdminProductInput.Version(value.Value));
}

public sealed record SelectPrimaryProductImageByAdminCommand(Guid ActorId, Guid Id, Guid ImageId, AdminProductVersionWrite Value) : IRequest<Result<ProductDto>>;
public sealed class SelectPrimaryProductImageByAdminCommandHandler(IProductAdministration service) : IRequestHandler<SelectPrimaryProductImageByAdminCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(SelectPrimaryProductImageByAdminCommand request, CancellationToken cancellationToken) => service.SelectPrimaryImageAsync(request.ActorId, request.Id, request.ImageId, request.Value, cancellationToken);
}
public sealed class SelectPrimaryProductImageByAdminCommandValidator : AbstractValidator<SelectPrimaryProductImageByAdminCommand>
{
    public SelectPrimaryProductImageByAdminCommandValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && value.ImageId != Guid.Empty && AdminProductInput.Version(value.Value));
}

public sealed record GetAdminProductQuery(Guid ActorId, Guid Id) : IRequest<Result<ProductDto>>;
public sealed class GetAdminProductQueryHandler(IProductAdministration service) : IRequestHandler<GetAdminProductQuery, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(GetAdminProductQuery request, CancellationToken cancellationToken) => service.ReadAsync(request.ActorId, request.Id, cancellationToken);
}
public sealed class GetAdminProductQueryValidator : AbstractValidator<GetAdminProductQuery>
{
    public GetAdminProductQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty);
}

public sealed record GetAdminProductsQuery(Guid ActorId, Guid StoreId, bool? Trash, int Page, int PageSize) : IRequest<Result<CatalogPage<ProductDto>>>;
public sealed class GetAdminProductsQueryHandler(IProductAdministration service) : IRequestHandler<GetAdminProductsQuery, Result<CatalogPage<ProductDto>>>
{
    public Task<Result<CatalogPage<ProductDto>>> Handle(GetAdminProductsQuery request, CancellationToken cancellationToken) => service.ListAsync(request.ActorId, request.StoreId, request.Trash, request.Page, request.PageSize, cancellationToken);
}
public sealed class GetAdminProductsQueryValidator : AbstractValidator<GetAdminProductsQuery>
{
    public GetAdminProductsQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.StoreId != Guid.Empty && AdminProductInput.Page(value.Page, value.PageSize));
}

public sealed record GetProductAuditQuery(Guid ActorId, Guid Id, int Page, int PageSize) : IRequest<Result<CatalogPage<ProductAuditDto>>>;
public sealed class GetProductAuditQueryHandler(IProductAdministration service) : IRequestHandler<GetProductAuditQuery, Result<CatalogPage<ProductAuditDto>>>
{
    public Task<Result<CatalogPage<ProductAuditDto>>> Handle(GetProductAuditQuery request, CancellationToken cancellationToken) => service.AuditAsync(request.ActorId, request.Id, request.Page, request.PageSize, cancellationToken);
}
public sealed class GetProductAuditQueryValidator : AbstractValidator<GetProductAuditQuery>
{
    public GetProductAuditQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && AdminProductInput.Page(value.Page, value.PageSize));
}

public sealed record GetAdminProductImageQuery(Guid ActorId, Guid Id, Guid ImageId, string Variant) : IRequest<Result<byte[]>>;
public sealed class GetAdminProductImageQueryHandler(IProductAdministration service) : IRequestHandler<GetAdminProductImageQuery, Result<byte[]>>
{
    public Task<Result<byte[]>> Handle(GetAdminProductImageQuery request, CancellationToken cancellationToken) => service.ReadImageAsync(request.ActorId, request.Id, request.ImageId, request.Variant, cancellationToken);
}
public sealed class GetAdminProductImageQueryValidator : AbstractValidator<GetAdminProductImageQuery>
{
    public GetAdminProductImageQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty && value.Id != Guid.Empty && value.ImageId != Guid.Empty && value.Variant is ("display" or "thumbnail"));
}
