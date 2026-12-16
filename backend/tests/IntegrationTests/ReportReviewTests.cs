using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Storage;
using HawalekNow.IntegrationTests.Fixtures.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class ReportReviewTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Manual_review_records_actor_reason_time_audit_and_version_without_automatic_content_action()
    {
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        await using var factory = new IdentityApiFactory(database, clock);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var receipt = await ReportReviewTestData.CreateAsync(factory, customer.Id, setup.Product.Id);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Admin);
        var route = $"/api/v1/admin/reports/{receipt.Id}";
        var dto = (await client.GetFromJsonAsync<AdminReportDto>(route))!;
        using var read = await client.GetAsync(route);
        var raw = await read.Content.ReadAsStringAsync();
        foreach (var field in new[] { "reporterId", "merchantUserId", "imageKey", "reviewedBy", "reviewReason", customer.Email })
            Assert.DoesNotContain(field, raw);
        var originalVersion = dto.RowVersion;
        using var begin = await client.PostReviewAsync(route, "UnderReview", dto.RowVersion, "بدء المراجعة", setup.Owner.Id);
        Assert.Equal(HttpStatusCode.OK, begin.StatusCode);
        dto = (await begin.Content.ReadFromJsonAsync<AdminReportDto>())!;
        Assert.NotEqual(originalVersion, dto.RowVersion);
        using var stale = await client.PostReviewAsync(route, "Resolved", originalVersion, "بلاغ صحيح");
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        clock.Advance(TimeSpan.FromMinutes(1));
        using var resolved = await client.PostReviewAsync(route, "Resolved", dto.RowVersion, "بلاغ صحيح");
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        dto = (await resolved.Content.ReadFromJsonAsync<AdminReportDto>())!;
        using var terminal = await client.PostReviewAsync(route, "Dismissed", dto.RowVersion, "لا إعادة فتح");
        Assert.Equal(HttpStatusCode.Conflict, terminal.StatusCode);
        await using var verify = database.CreateContext();
        var report = await verify.Set<Report>().SingleAsync(value => value.Id == receipt.Id);
        Assert.Equal(ReportStatus.Resolved, report.Status);
        Assert.Equal(setup.Admin.Id, report.ReviewedBy);
        Assert.Equal("بلاغ صحيح", report.ReviewReason);
        Assert.Equal(clock.GetUtcNow(), report.ReviewedAt);
        var audits = await verify.Set<AuditEntry>().Where(value => value.TargetKind == "Report" && value.TargetId == receipt.Id)
            .OrderBy(value => value.OccurredAt).ToArrayAsync();
        Assert.Equal(2, audits.Length);
        Assert.All(audits, value => Assert.Equal(setup.Admin.Id, value.ActorId));
        Assert.Equal("Open", audits[0].PreviousState);
        Assert.Equal("UnderReview", audits[0].CurrentState);
        Assert.Equal("UnderReview", audits[1].PreviousState);
        Assert.Equal("Resolved", audits[1].CurrentState);
        Assert.Equal("بلاغ صحيح", audits[1].Reason);
        Assert.False((await verify.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).IsHidden);
        var store = await verify.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id);
        Assert.False(store.IsHidden);
        Assert.False(store.IsSuspended);
    }

    [Fact]
    public async Task Concurrent_reviews_with_one_version_commit_one_decision_and_one_audit()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var secondAdmin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var receipt = await ReportReviewTestData.CreateAsync(factory, customer.Id, setup.Product.Id);
        string version;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IReportReviewService>();
            var open = (await service.GetAsync(setup.Admin.Id, receipt.Id, default)).Value;
            version = (await service.ReviewAsync(setup.Admin.Id, receipt.Id, "UnderReview", open.RowVersion, "manual start", default)).Value.RowVersion;
        }
        var results = await Task.WhenAll(new[] { setup.Admin.Id, secondAdmin.Id }.Select(async actor =>
        {
            await using var scope = factory.Services.CreateAsyncScope();
            return await scope.ServiceProvider.GetRequiredService<IReportReviewService>().ReviewAsync(actor, receipt.Id,
                "Resolved", version, "manual decision", default);
        }));
        Assert.Single(results, value => value.IsSuccess);
        Assert.Equal(ErrorKind.Conflict, Assert.Single(results, value => !value.IsSuccess).Error!.Kind);
        await using var verify = database.CreateContext();
        Assert.Equal(2, await verify.Set<AuditEntry>().CountAsync(value => value.TargetKind == "Report" && value.TargetId == receipt.Id));
        Assert.Equal(ReportStatus.Resolved, (await verify.Set<Report>().SingleAsync(value => value.Id == receipt.Id)).Status);
    }

    [Fact]
    public async Task Failed_save_rolls_back_review_and_audit_together()
    {
        var files = new LocalFileStorage(StoreTestData.Root(), TimeProvider.System);
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var receipt = await ReportReviewTestData.CreateAsync(factory, customer.Id, setup.Product.Id);
        await using (var context = ReportTestData.Context(database, new RejectReportSave()))
        {
            var service = ReportReviewTestData.Service(database, context, files);
            var dto = (await service.GetAsync(setup.Admin.Id, receipt.Id, default)).Value;
            Assert.Equal(ErrorKind.Conflict, (await service.ReviewAsync(setup.Admin.Id, receipt.Id, "UnderReview", dto.RowVersion, "reason", default)).Error!.Kind);
        }
        await using var verify = database.CreateContext();
        Assert.Equal(ReportStatus.Open, (await verify.Set<Report>().SingleAsync(value => value.Id == receipt.Id)).Status);
        Assert.False(await verify.Set<AuditEntry>().AnyAsync(value => value.TargetKind == "Report" && value.TargetId == receipt.Id));
    }

    [Fact]
    public async Task Admin_only_attachment_streams_png_and_omits_all_private_storage_identifiers()
    {
        var root = StoreTestData.Root();
        await using var factory = new IdentityApiFactory(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var receipt = await ReportReviewTestData.CreateAsync(factory, customer.Id, setup.Product.Id, StorageTestImages.Png());
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Admin);
        using var image = await client.GetAsync($"/api/v1/admin/reports/{receipt.Id}/attachment");
        Assert.Equal(HttpStatusCode.OK, image.StatusCode);
        Assert.Equal("image/png", image.Content.Headers.ContentType!.MediaType);
        Assert.True(image.Headers.CacheControl?.NoStore);
        Assert.Equal("nosniff", Assert.Single(image.Headers.GetValues("X-Content-Type-Options")));
        await using var verify = database.CreateContext();
        var key = (await verify.Set<Report>().SingleAsync(value => value.Id == receipt.Id)).ImageKey!;
        Assert.Equal(await new LocalFileStorage(root, TimeProvider.System).ReadImageAsync(key, default), await image.Content.ReadAsByteArrayAsync());
        using var reporterClient = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(reporterClient, customer);
        using var ownDenied = await reporterClient.GetAsync($"/api/v1/admin/reports/{receipt.Id}/attachment");
        Assert.Equal(HttpStatusCode.Forbidden, ownDenied.StatusCode);
        using var anonymous = factory.CreateHttpsClient();
        foreach (var path in new[] { $"/{key}.png", $"/files/{key}.png", $"/App_Data/StoreFiles/{key}.png", $"/api/v1/reports/{receipt.Id}/attachment" })
        {
            using var direct = await anonymous.GetAsync(path);
            Assert.Equal(HttpStatusCode.NotFound, direct.StatusCode);
            Assert.Equal("application/problem+json", direct.Content.Headers.ContentType?.MediaType);
            var body = await direct.Content.ReadAsStringAsync();
            Assert.DoesNotContain(key, body);
            Assert.DoesNotContain(root, body);
        }
        var otherCustomer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var otherClient = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(otherClient, otherCustomer);
        using var otherDenied = await otherClient.GetAsync($"/api/v1/admin/reports/{receipt.Id}/attachment");
        Assert.Equal(HttpStatusCode.Forbidden, otherDenied.StatusCode);
        using var merchantClient = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(merchantClient, setup.Owner);
        using var merchantDenied = await merchantClient.GetAsync($"/api/v1/admin/reports/{receipt.Id}/attachment");
        Assert.Equal(HttpStatusCode.Forbidden, merchantDenied.StatusCode);
        var plain = await ReportReviewTestData.CreateAsync(factory, customer.Id, setup.Product.Id);
        using var missing = await client.GetAsync($"/api/v1/admin/reports/{plain.Id}/attachment");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Theory]
    [InlineData("guest", 401)]
    [InlineData("customer", 403)]
    [InlineData("merchant", 403)]
    public async Task Other_principals_cannot_read_review_or_fetch_even_their_own_report_image(string principal, int expected)
    {
        await using var factory = new IdentityApiFactory(database);
        using var client = factory.CreateHttpsClient();
        if (principal != "guest")
            await MerchantTestAccounts.LoginAsync(client, await MerchantTestAccounts.CreateAsync(factory,
                principal == "customer" ? AccountType.Customer : AccountType.Merchant));
        var id = Guid.NewGuid();
        foreach (var route in new[] { "/api/v1/admin/reports", $"/api/v1/admin/reports/{id}", $"/api/v1/admin/reports/{id}/attachment" })
        {
            using var response = await client.GetAsync(route);
            Assert.Equal(expected, (int)response.StatusCode);
        }
        using var review = await client.PostReviewAsync($"/api/v1/admin/reports/{id}", "Dismissed", Convert.ToBase64String(new byte[8]), "manual");
        Assert.Equal(expected, (int)review.StatusCode);
    }

    [Fact]
    public async Task Service_rechecks_live_admin_confirmation_and_validation_stays_generic()
    {
        await using var factory = new IdentityApiFactory(database);
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var unconfirmed = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin, false);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IReportReviewService>();
        Assert.Equal(ErrorKind.Forbidden, (await service.ListAsync(unconfirmed.Id, 1, 20, default)).Error!.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await service.GetAsync(customer.Id, Guid.NewGuid(), default)).Error!.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await service.AttachmentAsync(customer.Id, Guid.NewGuid(), default)).Error!.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await service.ReviewAsync(customer.Id, Guid.NewGuid(), "Dismissed", Convert.ToBase64String(new byte[8]), "manual", default)).Error!.Kind);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, admin);
        using var invalid = await client.PostReviewAsync("/api/v1/admin/reports/" + Guid.NewGuid(), "Open", "invalid", " ");
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.DoesNotContain("\"errors\"", await invalid.Content.ReadAsStringAsync());
        using var csrf = await client.PutAsJsonAsync($"/api/v1/admin/reports/{Guid.NewGuid()}/review", new { status = "Dismissed", rowVersion = Convert.ToBase64String(new byte[8]), reason = "manual" });
        Assert.Equal(HttpStatusCode.BadRequest, csrf.StatusCode);
    }
}
