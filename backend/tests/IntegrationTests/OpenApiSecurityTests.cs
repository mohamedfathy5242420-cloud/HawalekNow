using System.Text.Json;
using HawalekNow.Api.Modules.Identity;
using HawalekNow.IntegrationTests.Fixtures.ApiFoundation;

namespace HawalekNow.IntegrationTests;

public sealed class OpenApiSecurityTests
{
    [Fact]
    public async Task Document_describes_cookie_sessions_and_actual_policies_without_protecting_public_operations()
    {
        await using var factory = new ApiFactory("Development");
        using var client = factory.CreateClient();
        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));
        var root = document.RootElement;
        var schemes = root.GetProperty("components").GetProperty("securitySchemes");
        var cookie = schemes.GetProperty("SessionCookie");
        Assert.Equal("apiKey", cookie.GetProperty("type").GetString());
        Assert.Equal("cookie", cookie.GetProperty("in").GetString());
        Assert.Equal(IdentityAuthentication.AccessCookie, cookie.GetProperty("name").GetString());
        Assert.False(schemes.TryGetProperty("Bearer", out _));
        Assert.False(root.TryGetProperty("security", out _));

        var paths = root.GetProperty("paths");
        foreach (var (path, policy) in new[]
        {
            ("/api/v1/identity/me", "authenticated session"),
            ("/api/v1/admin/reports", "AdminOnly"),
            ("/api/v1/me/favorites/products", "VerifiedCustomer"),
            ("/api/v1/merchants/account", "VerifiedMerchantSetup"),
            ("/api/v1/merchants/account/publishing-access", "ApprovedMerchant")
        })
        {
            var operation = paths.GetProperty(path).GetProperty("get");
            var requirement = Assert.Single(operation.GetProperty("security").EnumerateArray());
            Assert.Empty(requirement.GetProperty("SessionCookie").EnumerateArray());
            Assert.Contains(policy, operation.GetProperty("description").GetString());
        }

        foreach (var (path, method) in new[]
        {
            ("/api/v1/health/live", "get"),
            ("/api/v1/search", "get"),
            ("/api/v1/identity/customers/register", "post"),
            ("/api/v1/identity/login", "post"),
            ("/api/v1/identity/refresh", "post")
        })
        {
            var operation = paths.GetProperty(path).GetProperty(method);
            Assert.True(!operation.TryGetProperty("security", out var security) || security.GetArrayLength() == 0);
        }
    }
}
