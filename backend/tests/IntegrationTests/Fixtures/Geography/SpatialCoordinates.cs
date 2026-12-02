using HawalekNow.Domain.Shared.Geography;
using HawalekNow.Infrastructure.Shared.Geography;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using NetTopologySuite.Geometries;

namespace HawalekNow.IntegrationTests;

public sealed class SpatialCoordinates
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Srid { get; set; }
}
