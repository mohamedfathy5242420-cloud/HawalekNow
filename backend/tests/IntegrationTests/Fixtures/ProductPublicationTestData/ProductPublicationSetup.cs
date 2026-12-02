using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed record ProductPublicationSetup(MerchantTestAccount Owner, MerchantTestAccount Admin, StoreDto Store, Product Product, Category Category, MerchantBranch[] Branches);
