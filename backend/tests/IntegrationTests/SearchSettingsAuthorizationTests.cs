using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class SearchSettingsAuthorizationTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    private const string Route = "/api/v1/admin/search/settings";

    [Fact]
    public async Task Only_admin_can_read_and_write_with_csrf_required_fields_version_and_atomic_audit()
    {
        await using var factory = new IdentityApiFactory(database);
        using var client = factory.CreateHttpsClient();
        var value = new SearchSettingsWrite(false, "AAAAAAAAAAA=", "اختبار الإعداد");
        using (var read = await client.GetAsync(Route))
            Assert.Equal(HttpStatusCode.Unauthorized, read.StatusCode);
        using (var write = await SearchSettingsTestRequests.PutAsync(client, value))
            Assert.Equal(HttpStatusCode.Unauthorized, write.StatusCode);
        foreach (var type in new[] { AccountType.Customer, AccountType.Merchant })
        {
            using var restricted = factory.CreateHttpsClient();
            await MerchantTestAccounts.LoginAsync(restricted, await MerchantTestAccounts.CreateAsync(factory, type));
            using var read = await restricted.GetAsync(Route);
            using var write = await SearchSettingsTestRequests.PutAsync(restricted, value);
            Assert.Equal(HttpStatusCode.Forbidden, read.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        }
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        await MerchantTestAccounts.LoginAsync(client, admin);
        var before = (await client.GetFromJsonAsync<SearchSettingsDto>(Route))!;
        Assert.True(before.ShowUnavailable);
        value = value with { RowVersion = before.RowVersion };
        using (var missingCsrf = await client.PutAsJsonAsync(Route, value))
            Assert.Equal(HttpStatusCode.BadRequest, missingCsrf.StatusCode);
        using (var missingBool = await SearchSettingsTestRequests.PutAsync(client, new { value.RowVersion, value.Reason }))
            Assert.Equal(HttpStatusCode.BadRequest, missingBool.StatusCode);
        using (var invalid = await SearchSettingsTestRequests.PutAsync(client, value with { Reason = " " }))
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        using (var invalid = await SearchSettingsTestRequests.PutAsync(client, value with { RowVersion = "invalid" }))
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        using (var updated = await SearchSettingsTestRequests.PutAsync(client, value))
        {
            Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
            Assert.True(updated.Headers.CacheControl?.NoStore);
            var after = (await updated.Content.ReadFromJsonAsync<SearchSettingsDto>())!;
            Assert.False(after.ShowUnavailable);
            Assert.NotEqual(before.RowVersion, after.RowVersion);
        }
        using (var stale = await SearchSettingsTestRequests.PutAsync(client, value))
            Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        await using var context = database.CreateContext();
        var audit = await context.Set<AuditEntry>().SingleAsync(item => item.Operation == "Search.Settings.Update");
        Assert.Equal(admin.Id, audit.ActorId);
        Assert.Equal("Visible", audit.PreviousState);
        Assert.Equal("Hidden", audit.CurrentState);
        Assert.Equal(value.Reason, audit.Reason);
    }
}
