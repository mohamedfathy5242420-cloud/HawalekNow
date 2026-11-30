using FluentValidation;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog;

public interface IProductImageService
{
    Task<Result<ProductDto>> UploadAsync(Guid actorId, Guid id, string rowVersion, Stream input, CancellationToken cancellationToken);
    Task<Result<ProductDto>> RemoveAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken);
    Task<Result<ProductDto>> SelectPrimaryAsync(Guid actorId, Guid id, Guid imageId, string rowVersion, CancellationToken cancellationToken);
    Task<Result<byte[]>> ReadAsync(Guid? actorId, Guid id, Guid imageId, string variant, CancellationToken cancellationToken);
}

public sealed record UploadProductImageCommand(Guid ActorId, Guid Id, string RowVersion, Stream Input) : IRequest<Result<ProductDto>>;
public sealed record RemoveProductImageCommand(Guid ActorId, Guid Id, Guid ImageId, string RowVersion) : IRequest<Result<ProductDto>>;
public sealed record SelectPrimaryProductImageCommand(Guid ActorId, Guid Id, Guid ImageId, string RowVersion) : IRequest<Result<ProductDto>>;
public sealed record GetProductImageQuery(Guid? ActorId, Guid Id, Guid ImageId, string Variant) : IRequest<Result<byte[]>>;

public sealed class UploadProductImageHandler(IProductImageService service) : IRequestHandler<UploadProductImageCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(UploadProductImageCommand request, CancellationToken cancellationToken) =>
        service.UploadAsync(request.ActorId, request.Id, request.RowVersion, request.Input, cancellationToken);
}
public sealed class RemoveProductImageHandler(IProductImageService service) : IRequestHandler<RemoveProductImageCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(RemoveProductImageCommand request, CancellationToken cancellationToken) =>
        service.RemoveAsync(request.ActorId, request.Id, request.ImageId, request.RowVersion, cancellationToken);
}
public sealed class SelectPrimaryProductImageHandler(IProductImageService service) : IRequestHandler<SelectPrimaryProductImageCommand, Result<ProductDto>>
{
    public Task<Result<ProductDto>> Handle(SelectPrimaryProductImageCommand request, CancellationToken cancellationToken) =>
        service.SelectPrimaryAsync(request.ActorId, request.Id, request.ImageId, request.RowVersion, cancellationToken);
}
public sealed class GetProductImageHandler(IProductImageService service) : IRequestHandler<GetProductImageQuery, Result<byte[]>>
{
    public Task<Result<byte[]>> Handle(GetProductImageQuery request, CancellationToken cancellationToken) =>
        service.ReadAsync(request.ActorId, request.Id, request.ImageId, request.Variant, cancellationToken);
}

public sealed class UploadProductImageValidator : AbstractValidator<UploadProductImageCommand>
{
    public UploadProductImageValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.RowVersion).Must(ProductInput.Version);
        RuleFor(value => value.Input).Must(value => value is { CanRead: true });
    }
}
public sealed class RemoveProductImageValidator : AbstractValidator<RemoveProductImageCommand>
{
    public RemoveProductImageValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.ImageId).NotEmpty(); RuleFor(value => value.RowVersion).Must(ProductInput.Version);
    }
}
public sealed class SelectPrimaryProductImageValidator : AbstractValidator<SelectPrimaryProductImageCommand>
{
    public SelectPrimaryProductImageValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty(); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.ImageId).NotEmpty(); RuleFor(value => value.RowVersion).Must(ProductInput.Version);
    }
}
public sealed class GetProductImageValidator : AbstractValidator<GetProductImageQuery>
{
    public GetProductImageValidator()
    {
        RuleFor(value => value.ActorId).Must(value => value != Guid.Empty); RuleFor(value => value.Id).NotEmpty(); RuleFor(value => value.ImageId).NotEmpty();
        RuleFor(value => value.Variant).Must(value => value is "display" or "thumbnail");
    }
}
