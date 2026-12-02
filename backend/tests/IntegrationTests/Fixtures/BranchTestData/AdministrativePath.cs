using HawalekNow.Application.Modules.Merchants;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Domain.Modules.Locations;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Locations;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;

namespace HawalekNow.IntegrationTests;

public sealed record AdministrativePath(Guid Governorate, Guid City, Guid Area);
