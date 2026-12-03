using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.CreateStore;

public sealed class CreateStoreHandler(IStoreService service) : IRequestHandler<CreateStoreCommand, Result<StoreDto>>
{
    public Task<Result<StoreDto>> Handle(
        CreateStoreCommand request,
        CancellationToken cancellationToken) =>
        service.CreateAsync(
            request.ActorId,
            request.Value,
            cancellationToken);
}
