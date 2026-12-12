using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.IntegrationTests.Fixtures.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class PickupPointReportTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Theory]
    [InlineData("WrongLocation")]
    [InlineData("MissingLocation")]
    [InlineData("UnsafeLocation")]
    [InlineData("UnusedLocation")]
    [InlineData("RequestAlternativeLocation")]
    [InlineData("Other")]
    public async Task Pickup_report_uses_existing_place_ownership_and_location_reason(string reason)
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0, listings: 0);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        using var response = await ReportTestData.CreateAsync(client, setup.Branches[0].Id, reason,
            kind: "pickup-points", actorId: setup.Owner.Id);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var receipt = (await response.Content.ReadFromJsonAsync<ReportReceipt>())!;
        Assert.Equal("PickupPoint", receipt.Kind);
        await using var context = database.CreateContext();
        var report = await context.Set<Report>().SingleAsync(value => value.Id == receipt.Id);
        Assert.Equal(customer.Id, report.ReporterId);
        Assert.Equal(setup.Store.Id, report.StoreId);
        Assert.Equal(setup.Owner.Id, report.MerchantUserId);
        Assert.Equal(setup.Branches[0].Id, report.TargetId);
        Assert.False((await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).IsHidden);
    }

    [Fact]
    public async Task Ordinary_branch_product_store_and_missing_identifiers_cannot_be_reported_as_pickup_points()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            await context.Set<MerchantBranch>().Where(value => value.Id == setup.Branches[0].Id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(value => value.Kind, MerchantPlaceKind.Branch));
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IReportService>();
        foreach (var id in new[] { setup.Branches[0].Id, setup.Product.Id, setup.Store.Id, Guid.NewGuid() })
            Assert.Equal(ErrorKind.NotFound, (await service.CreatePickupPointAsync(customer.Id, id, "Other", null, null, default)).Error!.Kind);
    }

    [Fact]
    public async Task Pickup_report_images_reuse_private_storage_and_ineligible_stores_are_rejected()
    {
        var root = StoreTestData.Root();
        await using var factory = new IdentityApiFactory(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        using var image = await ReportTestData.CreateAsync(client, setup.Branches[0].Id, "UnsafeLocation", StorageTestImages.Png(), kind: "pickup-points");
        Assert.Equal(HttpStatusCode.OK, image.StatusCode);
        var receipt = (await image.Content.ReadFromJsonAsync<ReportReceipt>())!;
        Assert.True(receipt.HasAttachment);
        Assert.DoesNotContain("imageKey", await image.Content.ReadAsStringAsync());
        using var reason = await ReportTestData.CreateAsync(client, setup.Branches[0].Id, "WrongPrice", kind: "pickup-points");
        Assert.Equal(HttpStatusCode.BadRequest, reason.StatusCode);
        await using (var context = database.CreateContext())
        {
            Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).TryModerate(StoreModerationAction.Hide, "private-review-reason"));
            await context.SaveChangesAsync();
        }
        using var hidden = await ReportTestData.CreateAsync(client, setup.Branches[0].Id, "Other", kind: "pickup-points");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }
}
