namespace HawalekNow.Application.Modules.Locations.Contracts;

public interface ILocationSearchSource
{
    IQueryable<LocationSearchArea> ActiveAreas { get; }
}
