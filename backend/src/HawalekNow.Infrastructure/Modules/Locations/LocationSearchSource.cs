using HawalekNow.Application.Modules.Locations.Contracts;
using HawalekNow.Domain.Modules.Locations;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Locations;

public sealed class LocationSearchSource(HawalekDbContext context) : ILocationSearchSource
{
    public IQueryable<LocationSearchArea> ActiveAreas =>
        from area in context.Set<Area>().AsNoTracking()
        join city in context.Set<City>().AsNoTracking() on new { area.CityId, area.GovernorateId } equals new { CityId = city.Id, city.GovernorateId }
        join governorate in context.Set<Governorate>().AsNoTracking() on city.GovernorateId equals governorate.Id
        where area.IsActive && city.IsActive && governorate.IsActive
        select new LocationSearchArea { Id = area.Id, CityId = city.Id, GovernorateId = governorate.Id, NameAr = area.NameAr, NameEn = area.NameEn };
}
