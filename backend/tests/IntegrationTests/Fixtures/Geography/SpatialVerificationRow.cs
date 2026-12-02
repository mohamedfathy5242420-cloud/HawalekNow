using HawalekNow.Domain.Shared.Geography;
using HawalekNow.Infrastructure.Shared.Geography;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using NetTopologySuite.Geometries;

namespace HawalekNow.IntegrationTests;

public sealed class SpatialVerificationRow
{
    public Guid Id { get; set; }
    public GeoPoint Place { get; set; }
}
