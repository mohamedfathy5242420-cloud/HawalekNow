using System.Collections.Immutable;
using FluentValidation;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog;

public sealed record ProductTrashDto(Guid Id, Guid StoreId, string Name, string Status, DateTimeOffset DeletedAt, DateTimeOffset PurgeAt,
    string RowVersion, ImmutableArray<ProductImageDto> Images);
public interface IProductLifecycleService
{
    Task<Result<ProductDto>> DeleteAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken);
    Task<Result<ProductDto>> RestoreAsync(Guid actorId, Guid id, string rowVersion, CancellationToken cancellationToken);
    Task<Result<CatalogPage<ProductTrashDto>>> TrashAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken);
}
public sealed record DeleteProductCommand(Guid ActorId, Guid Id, string RowVersion) : IRequest<Result<ProductDto>>;
public sealed record RestoreProductCommand(Guid ActorId, Guid Id, string RowVersion) : IRequest<Result<ProductDto>>;
public sealed record GetProductTrashQuery(Guid ActorId, Guid StoreId, int Page = 1, int PageSize = 20) : IRequest<Result<CatalogPage<ProductTrashDto>>>;
public sealed class DeleteProductHandler(IProductLifecycleService service) : IRequestHandler<DeleteProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(DeleteProductCommand request, CancellationToken cancellationToken) => service.DeleteAsync(request.ActorId, request.Id, request.RowVersion, cancellationToken);
}
public sealed class RestoreProductHandler(IProductLifecycleService service) : IRequestHandler<RestoreProductCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(RestoreProductCommand request, CancellationToken cancellationToken) => service.RestoreAsync(request.ActorId, request.Id, request.RowVersion, cancellationToken);
}
public sealed class GetProductTrashHandler(IProductLifecycleService service) : IRequestHandler<GetProductTrashQuery, Result<CatalogPage<ProductTrashDto>>>
{
    public Task<Result<CatalogPage<ProductTrashDto>>> Handle(GetProductTrashQuery request, CancellationToken cancellationToken) => service.TrashAsync(request.ActorId, request.StoreId, request.Page, request.PageSize, cancellationToken);
}
public sealed class DeleteProductValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductValidator() { RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.RowVersion).Must(ProductInput.Version); }
}
public sealed class RestoreProductValidator : AbstractValidator<RestoreProductCommand>
{
    public RestoreProductValidator() { RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.RowVersion).Must(ProductInput.Version); }
}
public sealed class GetProductTrashValidator : AbstractValidator<GetProductTrashQuery>
{
    public GetProductTrashValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000); RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
