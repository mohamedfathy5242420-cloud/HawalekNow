using System.Net;
using System.Text.Json;

namespace HawalekNow.IntegrationTests;

public sealed class P08ApiDescriptionTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Development_OpenAPI_and_Scalar_describe_capture_owner_queries_and_safe_admin_recovery()
    {
        await using var factory = new IdentityApiFactory(database);
        using var client = factory.CreateHttpsClient();
        using var response = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var paths = document.RootElement.GetProperty("paths");
        foreach (var (path, method) in new[]
        {
            ("/api/v1/analytics/visitor", "get"), ("/api/v1/analytics/events", "post"),
            ("/api/v1/me/analytics/stores/{storeId}", "get"), ("/api/v1/me/analytics/stores/{storeId}/products", "get"),
            ("/api/v1/admin/operations", "get"), ("/api/v1/admin/operations/outbox", "get"),
            ("/api/v1/admin/operations/outbox/{id}/retry", "post")
        })
            Assert.True(paths.GetProperty(path).TryGetProperty(method, out _));
        var retry = paths.GetProperty("/api/v1/admin/operations/outbox/{id}/retry").GetProperty("post");
        Assert.True(retry.GetProperty("responses").TryGetProperty("409", out _));
        Assert.Contains(retry.GetProperty("parameters").EnumerateArray(), value => value.GetProperty("name").GetString() == "X-CSRF-TOKEN");
        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");
        var capture = schemas.EnumerateObject().Single(value => value.Name.EndsWith("AnalyticsWrite", StringComparison.Ordinal)).Value;
        Assert.Equal(new[] { "eventId", "eventType", "targetId", "targetType" }, capture.GetProperty("properties").EnumerateObject().Select(value => value.Name).Order());
        var metadata = schemas.EnumerateObject().Single(value => value.Name.EndsWith("OutboxOperationalDto", StringComparison.Ordinal)).Value.GetProperty("properties");
        Assert.True(metadata.TryGetProperty("supportsRecovery", out _));
        foreach (var name in new[] { "subjectId", "protectedPayload", "email", "exception", "reporterId" })
            Assert.False(metadata.TryGetProperty(name, out _));
        var description = document.RootElement.GetProperty("info").GetProperty("description").GetString()!;
        foreach (var term in new[] { "rolling30-minute", "Current favorites", "without linking or merging", "never proves", "SupportsRecovery", "safe fallback" })
            Assert.Contains(term, description);
        using var scalar = await client.GetAsync("/scalar/v1");
        Assert.Equal(HttpStatusCode.OK, scalar.StatusCode);
        Assert.Contains("HawalekNow API", await scalar.Content.ReadAsStringAsync());
    }
}
