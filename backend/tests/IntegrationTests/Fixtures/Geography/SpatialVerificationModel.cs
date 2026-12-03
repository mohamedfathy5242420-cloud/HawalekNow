using HawalekNow.Domain.Shared.Geography;
using HawalekNow.Infrastructure.Shared.Geography;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using NetTopologySuite.Geometries;

namespace HawalekNow.IntegrationTests;

public sealed class SpatialVerificationModel(ModelCustomizerDependencies dependencies) : ModelCustomizer(dependencies)
{
    public override void Customize(ModelBuilder modelBuilder, DbContext context)
    {
        base.Customize(modelBuilder, context);
        var row = modelBuilder.Entity<SpatialVerificationRow>();
        row.ToTable("P03SpatialVerification", "operations");
        row.HasKey(value => value.Id);
        row.Property(value => value.Place).HasGeographyPoint();
    }
}
