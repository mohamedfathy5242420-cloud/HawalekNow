using System.Net;
using HawalekNow.Application.Modules.Catalog;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class ProductAccountLifecycleTests : ProductTrashFixture
{
    private async Task<ProductDto> AddDraftAsync(ProductPublicationSetup seed, string name)
    {
        await using var context = Database.CreateContext(); var service = ProductPublicationTestData.Service(context, Clock);
        var product = (await service.CreateAsync(seed.Owner.Id, seed.Store.Id, new(name, "details", CategoryId: seed.Category.Id), default)).Value;
        return (await ProductImageTestData.Service(Database, context, Files, Clock).UploadAsync(seed.Owner.Id, product.Id, product.RowVersion, new MemoryStream(StorageTestImages.Png(2, 2)), default)).Value;
    }
    private async Task<Guid> DeleteAccountAsync(MerchantTestAccount owner)
    {
        using var browser = Factory.CreateHttpsClient(); await MerchantTestAccounts.LoginAsync(browser, owner);
        using var response = await browser.DeleteBrowserAsync("/api/v1/identity/account", new { password = owner.Password }); Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var me = await browser.GetAsync("/api/v1/identity/me"); Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
        await using var context = Database.CreateContext(); return (await context.Set<AccountDeletion>().SingleAsync(value => value.UserId == owner.Id)).Generation;
    }
    private async Task PurgeAccountAsync(Guid ownerId, Guid generation)
    { await using var scope = Factory.Services.CreateAsyncScope(); await scope.ServiceProvider.GetRequiredService<AccountPurgeJob>().RunAsync(ownerId, generation, default); }

    [Fact]
    public async Task Actual_Identity_delete_and_OTP_recovery_hide_then_restore_eligible_product_photos_but_do_not_untrash_products_or_reuse_old_sessions()
    {
        var setup = await SetupAsync(); var trash = await AddDraftAsync(setup.Seed, "separate trash"); trash = await DeleteAsync(setup.Seed.Owner.Id, trash);
        using var owner = Factory.CreateHttpsClient(); using var guest = Factory.CreateHttpsClient(); await MerchantTestAccounts.LoginAsync(owner, setup.Seed.Owner);
        using (var response = await owner.DeleteBrowserAsync("/api/v1/identity/account", new { password = setup.Seed.Owner.Password })) Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}")) Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}/images/{setup.Product.Images[0].Id}/display")) Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await owner.GetAsync($"/api/v1/merchants/products/{setup.Product.Id}")) Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        await using (var context = Database.CreateContext())
        { Assert.Equal(2, await context.Set<Product>().CountAsync(value => value.StoreId == setup.Seed.Store.Id)); Assert.Equal(2, await context.Set<ProductImage>().CountAsync()); Assert.False(await context.Set<OutboxMessage>().AnyAsync(value => value.Kind == StoredImageDeleteHandler.KindName)); }
        Clock.Advance(TimeSpan.FromDays(1));
        using (var response = await owner.PostBrowserJsonAsync("/api/v1/identity/recovery/request", new { accountType = "Merchant", email = setup.Seed.Owner.Email })) Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        EmailOtpPayload recovery;
        await using (var context = Database.CreateContext())
        {
            var messages = await context.Set<OutboxMessage>().Where(value => value.Kind == EmailOtpHandler.MessageKind && value.ProtectedPayload != "").OrderByDescending(value => value.Id).ToArrayAsync();
            recovery = messages.Select(value => Protection.Unprotect<EmailOtpPayload>(value.Kind, value.ProtectedPayload)).First(value => value.UserId == setup.Seed.Owner.Id && value.Purpose == OtpPurpose.AccountRecovery);
        }
        using (var response = await owner.PostBrowserJsonAsync("/api/v1/identity/recovery/verify", new { accountType = "Merchant", email = setup.Seed.Owner.Email, code = recovery.Code })) Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using (var response = await owner.GetAsync("/api/v1/identity/me")) Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}")) Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}/images/{setup.Product.Images[0].Id}/thumbnail")) Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using (var response = await guest.GetAsync($"/api/v1/products/{trash.Id}")) Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await MerchantTestAccounts.LoginAsync(owner, setup.Seed.Owner);
        await using var read = Database.CreateContext(); Assert.NotNull((await read.Set<Product>().SingleAsync(value => value.Id == trash.Id)).DeletedAt);
        Assert.Equal(MerchantApprovalStatus.Approved, (await read.Set<MerchantAccount>().SingleAsync(value => value.Id == setup.Seed.Owner.ProfileId)).Status);
        Assert.Single(await read.Set<AccountDeletionAudit>().Where(value => value.UserId == setup.Seed.Owner.Id && value.Kind == AccountDeletionEvent.Recovered).ToArrayAsync());
        Assert.Equal(4, Directory.EnumerateFiles(Root, "*.png").Count());
    }

    [Fact]
    public async Task Actual_account_final_purge_captures_Draft_Published_Trash_images_and_logo_before_cascade_and_preserves_other_owner_and_audit()
    {
        var setup = await SetupAsync(); var draft = await AddDraftAsync(setup.Seed, "draft"); var trash = await AddDraftAsync(setup.Seed, "trash");
        trash = await DeleteAsync(setup.Seed.Owner.Id, trash); var other = await SetupAsync(); string[] keys; string logo;
        await using (var context = Database.CreateContext())
        {
            var store = (await StoreTestData.Service(Database, context, Files, Clock).ChangeLogoAsync(setup.Seed.Owner.Id, setup.Seed.Store.Id,
                setup.Seed.Store.RowVersion, new MemoryStream(StorageTestImages.Png()), default)); Assert.True(store.IsSuccess);
            logo = (await context.Set<Store>().SingleAsync(value => value.Id == setup.Seed.Store.Id)).LogoKey!;
            var ids = new[] { setup.Product.Id, draft.Id, trash.Id };
            var images = await context.Set<ProductImage>().Where(value => ids.Contains(value.ProductId)).ToArrayAsync();
            keys = images.SelectMany(value => new[] { value.DisplayKey, value.ThumbnailKey }).Append(logo).ToArray(); Assert.Equal(7, keys.Length);
        }
        var generation = await DeleteAccountAsync(setup.Seed.Owner); Clock.Advance(TimeSpan.FromDays(31));
        await PurgeAccountAsync(setup.Seed.Owner.Id, generation); await PurgeAccountAsync(setup.Seed.Owner.Id, generation);
        await using (var context = Database.CreateContext())
        {
            Assert.False(await context.Set<ApplicationUser>().AnyAsync(value => value.Id == setup.Seed.Owner.Id)); Assert.False(await context.Set<Store>().AnyAsync(value => value.Id == setup.Seed.Store.Id));
            Assert.False(await context.Set<Product>().AnyAsync(value => value.StoreId == setup.Seed.Store.Id));
            Assert.True(await context.Set<Product>().AnyAsync(value => value.Id == other.Product.Id));
            Assert.Equal(3, await context.Set<AuditEntry>().CountAsync(value => value.Operation == "Product.AccountPurge" && value.ActorId == setup.Seed.Owner.Id));
            Assert.Single(await context.Set<AccountDeletionAudit>().Where(value => value.UserId == setup.Seed.Owner.Id && value.Kind == AccountDeletionEvent.Purged).ToArrayAsync());
            Assert.Equal(6, await context.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName && value.SubjectId == setup.Seed.Owner.Id));
            Assert.Single(await context.Set<OutboxMessage>().Where(value => value.Kind == LogoDeleteHandler.KindName && value.SubjectId == setup.Seed.Owner.Id).ToArrayAsync());
            Assert.Equal(2, await context.Set<ReservedIdentifier>().CountAsync(value => value.AccountType == AccountType.Merchant));
        }
        foreach (var key in keys) Assert.NotNull(await Files.ReadImageAsync(key, default));
        await PumpAsync(); await PumpAsync(); foreach (var key in keys) Assert.Null(await Files.ReadImageAsync(key, default));
        using var guest = Factory.CreateHttpsClient(); using var response = await guest.GetAsync($"/api/v1/products/{other.Product.Id}/images/{other.Product.Images[0].Id}/display"); Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, Directory.EnumerateFiles(Root, "*.png").Count());
    }

    [Fact]
    public async Task Failure_after_actual_Identity_product_cascade_rolls_back_user_products_audit_and_image_intents_then_retry_cleans_files()
    {
        var setup = await SetupAsync(); var generation = await DeleteAccountAsync(setup.Seed.Owner); Clock.Advance(TimeSpan.FromDays(30));
        var failure = new FailAfterAccountCascade(setup.Seed.Owner.Id, setup.Product.Id);
        await RestartAsync(configure: services => services.AddDbContext<HawalekDbContext>(options => options.AddInterceptors(failure)));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => PurgeAccountAsync(setup.Seed.Owner.Id, generation)); Assert.Equal("Account purge failed.", error.Message);
        Assert.True(failure.SawCascadeAuditAndIntents);
        await using (var context = Database.CreateContext())
        {
            Assert.Equal(AccountAccessStatus.Deleted, (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Seed.Owner.Id)).AccessStatus);
            Assert.True(await context.Set<Store>().AnyAsync(value => value.Id == setup.Seed.Store.Id)); Assert.Single(await context.Set<ProductImage>().Where(value => value.ProductId == setup.Product.Id).ToArrayAsync());
            Assert.False(await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation == "Product.AccountPurge"));
            Assert.False(await context.Set<OutboxMessage>().AnyAsync(value => value.Kind == StoredImageDeleteHandler.KindName)); Assert.Empty(await context.Set<ReservedIdentifier>().ToArrayAsync());
        }
        Assert.Equal(2, Directory.EnumerateFiles(Root, "*.png").Count()); await RestartAsync();
        await PurgeAccountAsync(setup.Seed.Owner.Id, generation); await PumpAsync(); await PumpAsync(); Assert.Empty(Directory.EnumerateFiles(Root, "*.png"));
    }

    private sealed class FailAfterAccountCascade(Guid ownerId, Guid productId) : SaveChangesInterceptor
    {
        public bool SawCascadeAuditAndIntents { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            if (!await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == productId && value.Operation == "Product.AccountPurge", cancellationToken)) return result;
            SawCascadeAuditAndIntents = context.Database.CurrentTransaction is not null && !await context.Set<Product>().AnyAsync(value => value.Id == productId, cancellationToken) &&
                !await context.Set<ApplicationUser>().AnyAsync(value => value.Id == ownerId, cancellationToken) &&
                await context.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName && value.SubjectId == ownerId, cancellationToken) == 2;
            throw new DbUpdateException("Test-only failure after real account/product cascade and image-intent SQL.");
        }
    }
}
