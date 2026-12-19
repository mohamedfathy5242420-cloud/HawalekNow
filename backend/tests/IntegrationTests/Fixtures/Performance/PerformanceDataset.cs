using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public sealed record PerformanceDataset(
    MerchantTestAccount[] Owners,
    MerchantTestAccount Admin,
    MerchantTestAccount Customer,
    Store[] Stores,
    Product[] Products,
    MerchantBranch[] Branches,
    Category[] Categories,
    AdministrativePath[] Areas);
