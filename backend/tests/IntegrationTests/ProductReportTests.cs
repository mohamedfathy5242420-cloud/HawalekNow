using System.Net;
using System.Net.Http.Json;
using System.Text;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Storage;
using HawalekNow.IntegrationTests.Fixtures.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class ProductReportTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Confirmed_customer_report_keeps_server_identity_private_and_never_hides_content()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        for (var index = 0; index < 3; index++)
        {
            using var response = await ReportTestData.CreateAsync(client, setup.Product.Id, note: "private-report-note", actorId: setup.Owner.Id);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            var raw = await response.Content.ReadAsStringAsync();
            foreach (var field in new[] { "reporterId", "merchantUserId", "imageKey", "reviewReason", "private-report-note" })
                Assert.DoesNotContain(field, raw);
            var receipt = (await response.Content.ReadFromJsonAsync<ReportReceipt>())!;
            Assert.Equal("Open", receipt.Status);
            Assert.Equal("Product", receipt.Kind);
            Assert.False(receipt.HasAttachment);
        }
        await using var verify = database.CreateContext();
        var reports = await verify.Set<Report>().Where(value => value.TargetId == setup.Product.Id).ToArrayAsync();
        Assert.Equal(3, reports.Length);
        Assert.All(reports, value =>
        {
            Assert.Equal(customer.Id, value.ReporterId);
            Assert.Equal(setup.Owner.Id, value.MerchantUserId);
            Assert.Equal(setup.Store.Id, value.StoreId);
        });
        var product = await verify.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id);
        Assert.False(product.IsHidden);
        Assert.Equal(ProductStatus.Published, product.Status);
        var store = await verify.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id);
        Assert.False(store.IsHidden);
        Assert.False(store.IsSuspended);
        Assert.False(await verify.Set<OutboxMessage>().AnyAsync(value => value.Kind.StartsWith("notifications.")));
    }

    [Fact]
    public async Task Image_is_reencoded_private_and_retained_by_reconciliation_after_restart()
    {
        var root = StoreTestData.Root();
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        await using var factory = new IdentityApiFactory(database, clock, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        using var response = await ReportTestData.CreateAsync(client, setup.Product.Id,
            image: StorageTestImages.Png(2, 2, "private-metadata-marker"));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var receipt = (await response.Content.ReadFromJsonAsync<ReportReceipt>())!;
        Assert.True(receipt.HasAttachment);
        string key;
        await using (var context = database.CreateContext())
            key = (await context.Set<Report>().SingleAsync(value => value.Id == receipt.Id)).ImageKey!;
        Assert.DoesNotContain(key, await response.Content.ReadAsStringAsync());
        var files = new LocalFileStorage(root, clock);
        var bytes = (await files.ReadImageAsync(key, default))!;
        Assert.DoesNotContain("private-metadata-marker", Encoding.ASCII.GetString(bytes));
        using var guest = factory.CreateHttpsClient();
        foreach (var route in new[] { $"/images/{key}.png", $"/api/v1/reports/{receipt.Id}/attachment", $"/api/v1/products/{setup.Product.Id}/images/{receipt.Id}/display" })
        {
            using var denied = await guest.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
        }
        var orphan = Guid.NewGuid().ToString("N");
        await files.WriteImageAsync(orphan, new MemoryStream(StorageTestImages.Png()), default);
        clock.Advance(TimeSpan.FromHours(25));
        await using (var scope = factory.Services.CreateAsyncScope())
            Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<LogoReconciliationJob>().RunAsync(default));
        var restarted = new LocalFileStorage(root, clock);
        Assert.Equal(bytes, await restarted.ReadImageAsync(key, default));
        Assert.Null(await restarted.ReadImageAsync(orphan, default));
    }

    [Fact]
    public async Task Transaction_failure_compensates_new_file_and_lost_commit_ack_retains_a_live_reference()
    {
        var root = StoreTestData.Root();
        var files = new LocalFileStorage(root, TimeProvider.System);
        await using var factory = new IdentityApiFactory(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        await using (var context = ReportTestData.Context(database, new RejectReportSave()))
        {
            var result = await ReportTestData.Service(database, context, files).CreateProductAsync(customer.Id, setup.Product.Id,
                "Other", null, new MemoryStream(StorageTestImages.Png()), default);
            Assert.Equal(ErrorKind.Conflict, result.Error!.Kind);
        }
        Assert.Empty(Directory.EnumerateFiles(root, "*.png"));
        await using (var context = ReportTestData.Context(database, new LoseReportCommitAcknowledgement()))
            await Assert.ThrowsAsync<InvalidOperationException>(() => ReportTestData.Service(database, context, files)
                .CreateProductAsync(customer.Id, setup.Product.Id, "Other", null, new MemoryStream(StorageTestImages.Png()), default));
        await using var verify = database.CreateContext();
        var report = await verify.Set<Report>().SingleAsync(value => value.TargetId == setup.Product.Id);
        Assert.NotNull(await files.ReadImageAsync(report.ImageKey!, default));
        await using var scope = factory.Services.CreateAsyncScope();
        Assert.False(await scope.ServiceProvider.GetRequiredService<StoredImageCleanup>().DeleteUnreferencedAsync(report.ImageKey!, default));
    }

    [Theory]
    [InlineData("guest", 401)]
    [InlineData("merchant", 403)]
    [InlineData("admin", 403)]
    public async Task Only_customer_policy_can_submit_reports(string principal, int expected)
    {
        await using var factory = new IdentityApiFactory(database);
        using var client = factory.CreateHttpsClient();
        if (principal != "guest")
            await MerchantTestAccounts.LoginAsync(client, await MerchantTestAccounts.CreateAsync(factory,
                principal == "admin" ? AccountType.Admin : AccountType.Merchant));
        using var response = await ReportTestData.CreateAsync(client, Guid.NewGuid());
        Assert.Equal(expected, (int)response.StatusCode);
    }

    [Fact]
    public async Task Unconfirmed_customer_reports_products_and_pickup_points_with_and_without_an_image()
    {
        var root = StoreTestData.Root();
        await using var factory = new IdentityApiFactory(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer, false);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        foreach (var image in new[] { null, StorageTestImages.Png() })
        {
            using var response = await ReportTestData.CreateAsync(client, setup.Product.Id, image: image);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(image is not null, (await response.Content.ReadFromJsonAsync<ReportReceipt>())!.HasAttachment);
        }
        // Past authorization, an unknown pickup point is a missing target rather than a refused account.
        using var pickup = await ReportTestData.CreateAsync(client, Guid.NewGuid(), "WrongLocation", kind: "pickup-points");
        Assert.Equal(HttpStatusCode.NotFound, pickup.StatusCode);
        await using var verify = database.CreateContext();
        Assert.Equal(2, await verify.Set<Report>().CountAsync(value => value.ReporterId == customer.Id));
    }

    [Fact]
    public async Task Merchant_deleted_customer_and_ineligible_target_are_rejected_in_direct_services()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var merchant = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant, false);
        var deleted = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        await using (var context = database.CreateContext())
        {
            (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == deleted.Id)).MarkDeleted();
            await context.SaveChangesAsync();
        }
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IReportService>();
        foreach (var actor in new[] { merchant.Id, deleted.Id })
            Assert.Equal(ErrorKind.Forbidden, (await service.CreateProductAsync(actor, setup.Product.Id, "Other", null, null, default)).Error!.Kind);
        Assert.Equal(ErrorKind.NotFound, (await service.CreateProductAsync(customer.Id, setup.Product.Id, "Other", null, null, default)).Error!.Kind);
        Assert.Equal(ErrorKind.NotFound, (await service.CreateProductAsync(customer.Id, setup.Store.Id, "Other", null, null, default)).Error!.Kind);
    }

    [Fact]
    public async Task Invalid_reason_image_multiple_files_and_missing_csrf_use_existing_safe_validation_contract()
    {
        var root = StoreTestData.Root();
        await using var factory = new IdentityApiFactory(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        foreach (var reason in new[] { "", "WrongLocation", "unknown" })
        {
            using var invalid = await ReportTestData.CreateAsync(client, setup.Product.Id, reason);
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
            Assert.DoesNotContain("\"errors\"", await invalid.Content.ReadAsStringAsync());
        }
        using var malicious = await ReportTestData.CreateAsync(client, setup.Product.Id, image: Encoding.UTF8.GetBytes("<svg>private</svg>"));
        Assert.Equal(HttpStatusCode.BadRequest, malicious.StatusCode);
        using var multiple = await ReportTestData.CreateAsync(client, setup.Product.Id, image: StorageTestImages.Png(), count: 2);
        Assert.Equal(HttpStatusCode.BadRequest, multiple.StatusCode);
        using var csrf = await client.PostAsync($"/api/v1/reports/products/{setup.Product.Id}", new MultipartFormDataContent());
        Assert.Equal(HttpStatusCode.BadRequest, csrf.StatusCode);
        await using var verify = database.CreateContext();
        Assert.False(await verify.Set<Report>().AnyAsync(value => value.TargetId == setup.Product.Id));
    }

    [Fact]
    public async Task Report_mutation_quota_applies_to_invalid_inputs_before_business_work()
    {
        await using var factory = new IdentityApiFactory(database);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        for (var index = 0; index < 60; index++)
        {
            using var response = await ReportTestData.CreateAsync(client, Guid.NewGuid(), "invalid");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
        using var limited = await ReportTestData.CreateAsync(client, Guid.NewGuid());
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.NotNull(limited.Headers.RetryAfter);
    }
}
