using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public static class SearchTestData
{
    public static async Task<ProductPublicationSetup> PreciseAsync(SqlDatabase database, IdentityApiFactory factory)
    {
        var seed = await ProductPublicationTestData.CreateAsync(database, factory, listings: 3);
        await using var context = database.CreateContext();
        var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == seed.Product.Id);
        Assert.True(product.TryPublish(true, new(true, 3, true), DateTimeOffset.UtcNow));
        await context.SaveChangesAsync();
        var targets = new[] { 999d, 1000d, 1001d };
        for (var index = 0; index < targets.Length; index++)
        {
            var longitude = targets[index] / 111319.49079327357;
            double measured = 0;
            for (var attempt = 0; attempt < 8; attempt++)
            {
                measured = await DistanceAsync(context, longitude);
                if (Math.Abs(measured - targets[index]) <= 0.00000001)
                    break;
                longitude *= targets[index] / measured;
            }
            // STDistance is floating point. Choose the representable coordinate on the
            // inclusive side of the 1000m boundary without changing the production radius.
            while (index == 1 && (measured = await DistanceAsync(context, longitude)) > 1000)
                longitude = Math.BitDecrement(longitude);
            Assert.InRange(measured, targets[index] - 0.000001, targets[index] + 0.000001);
            await context.Database.ExecuteSqlInterpolatedAsync($"UPDATE merchants.Branches SET Position=geography::Point(0,{longitude},4326) WHERE Id={seed.Branches[index].Id}");
        }
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
        return seed;
    }

    private static Task<double> DistanceAsync(HawalekDbContext context, double longitude) => context.Database.SqlQuery<double>($"SELECT geography::Point(0,0,4326).STDistance(geography::Point(0,{longitude},4326)) AS [Value]").SingleAsync();
}
