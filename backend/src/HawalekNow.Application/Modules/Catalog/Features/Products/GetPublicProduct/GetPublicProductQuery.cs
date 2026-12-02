using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicProduct;

public sealed record GetPublicProductQuery(Guid Id) : IRequest<Result<PublicProductDto>>;
