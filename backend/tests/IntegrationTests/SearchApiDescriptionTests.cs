using System.Net;
using System.Text.Json;

namespace HawalekNow.IntegrationTests;

public sealed class SearchApiDescriptionTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Development_openapi_and_scalar_expose_public_search_and_versioned_admin_setting_contracts()
    {
        await using var factory = new IdentityApiFactory(database);
        using var client = factory.CreateHttpsClient();
        using var response = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/v1/search").TryGetProperty("get", out _));
        Assert.True(paths.GetProperty("/api/v1/search/products").TryGetProperty("get", out _));
        var settings = paths.GetProperty("/api/v1/admin/search/settings");
        Assert.True(settings.TryGetProperty("get", out _));
        Assert.True(settings.GetProperty("put").GetProperty("responses").TryGetProperty("409", out _));
        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");
        var write = schemas.EnumerateObject().Single(value => value.Name.EndsWith("SearchSettingsWrite", StringComparison.Ordinal)).Value;
        Assert.Contains("showUnavailable", write.GetProperty("required").EnumerateArray().Select(value => value.GetString()));
        using var scalar = await client.GetAsync("/scalar/v1");
        Assert.Equal(HttpStatusCode.OK, scalar.StatusCode);
        Assert.Contains("HawalekNow API", await scalar.Content.ReadAsStringAsync());
    }
}
