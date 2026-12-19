using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Domain.Modules.Analytics;
using HawalekNow.Domain.Modules.Notifications;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Notifications;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.DatabaseRecovery;
using HawalekNow.IntegrationTests.Fixtures.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class DatabaseRecoveryTests
{
    [Fact]
    public async Task Full_migration_chain_rolls_back_an_empty_fixture_and_reapplies_with_trusted_constraints()
    {
        var database = new SqlDatabase { InitialMigration = "0" };
        try
        {
            await database.InitializeAsync();
            await using var context = database.CreateContext();
            var migrations = context.Database.GetMigrations().ToArray();
            Assert.NotEmpty(migrations);
            Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
            await context.Database.MigrateAsync();
            Assert.Equal(migrations, await context.Database.GetAppliedMigrationsAsync());
            await context.GetService<IMigrator>().MigrateAsync("0");
            Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
            await context.Database.MigrateAsync();
            Assert.Equal(migrations, await context.Database.GetAppliedMigrationsAsync());
            Assert.Equal(0, await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.foreign_keys WHERE is_disabled=1 OR is_not_trusted=1").SingleAsync());
            Assert.Equal(0, await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.check_constraints WHERE is_disabled=1 OR is_not_trusted=1").SingleAsync());
            Assert.Equal(0, await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.indexes WHERE is_disabled=1 AND is_hypothetical=0").SingleAsync());
            Assert.Equal(1, await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.fulltext_catalogs").SingleAsync());
            var foreignKeys = await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.foreign_keys").SingleAsync();
            var checks = await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.check_constraints").SingleAsync();
            var indexes = await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.indexes WHERE index_id>0 AND object_id IN (SELECT object_id FROM sys.tables WHERE is_ms_shipped=0)").SingleAsync();
            var versions = await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.columns WHERE TYPE_NAME(system_type_id) IN (N'timestamp',N'rowversion') AND object_id IN (SELECT object_id FROM sys.tables WHERE is_ms_shipped=0)").SingleAsync();
            Assert.All(new[] { foreignKeys, checks, indexes, versions }, count => Assert.True(count > 0));
            Console.WriteLine($"P09 schema inventory: foreignKeys={foreignKeys}; checks={checks}; indexes={indexes}; rowVersions={versions}.");
            Console.WriteLine($"P09 migration drill: migrations={migrations.Length}; empty -> latest -> 0 -> latest; disabled/untrusted constraints=0; full-text catalog=1.");
        }
        finally
        {
            await database.DisposeAsync();
        }
    }

    [Fact]
    public async Task P07_shaped_rows_and_v1_ciphertext_survive_P08_upgrade_supported_rollback_and_reapplication()
    {
        const string predecessor = "20261212163114_P07ReportNotificationOutbox";
        var database = new SqlDatabase { InitialMigration = predecessor };
        try
        {
            await database.InitializeAsync();
            var protection = new PayloadProtection(TestIdentityConfiguration.Create(database.ConnectionString, database.IdentifierKey));
            const string kind = "migration.fixture";
            var payload = protection.Protect(kind, new { Marker = "P07-shaped synthetic fixture" });
            var id = Guid.CreateVersion7();
            var actor = Guid.CreateVersion7();
            var auditId = Guid.CreateVersion7();
            var now = DateTimeOffset.UtcNow;
            await using var context = database.CreateContext();
            await context.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO operations.Outbox (Id,Kind,ProtectedPayload,CreatedAt,NextAttemptAt,State,Attempts) VALUES ({id},{kind},{payload},{now},{now},1,0)");
            await context.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO operations.AuditEntries (Id,ActorId,Operation,TargetKind,TargetId,OccurredAt,PreviousState,CurrentState) VALUES ({auditId},{actor},N'MigrationFixture',N'Fixture',{id},{now},N'Before',N'After')");
            for (var attempt = 0; attempt < 2; attempt++)
            {
                await context.Database.MigrateAsync();
                var restored = await context.Set<OutboxMessage>().AsNoTracking().SingleAsync(value => value.Id == id);
                Assert.Equal(0, restored.RecoveryAttempts);
                Assert.Null(restored.CorrelationId);
                Assert.Equal(SHA256.HashData(Encoding.UTF8.GetBytes(payload)), SHA256.HashData(Encoding.UTF8.GetBytes(restored.ProtectedPayload)));
                Assert.Equal("P07-shaped synthetic fixture", protection.Unprotect<JsonElement>(kind, restored.ProtectedPayload).GetProperty("Marker").GetString());
                var audit = await context.Set<AuditEntry>().AsNoTracking().SingleAsync(value => value.Id == auditId);
                Assert.Equal("Before", audit.PreviousState);
                Assert.Equal("After", audit.CurrentState);
                Assert.Null(audit.PreviousValues);
                Assert.Null(audit.CurrentValues);
                if (attempt == 0)
                    await context.GetService<IMigrator>().MigrateAsync(predecessor);
            }
            Console.WriteLine("P09 compatibility drill: P07-shaped synthetic Outbox/Audit rows and v1 ciphertext retained through P08 upgrade, rollback and reapply; no populated Analytics rollback claimed.");
        }
        finally
        {
            await database.DisposeAsync();
        }
    }

    [Fact]
    public async Task Copy_only_backup_restores_to_a_new_database_and_recovers_real_TLS_API_files_cookies_and_encrypted_delivery()
    {
        var database = new SqlDatabase();
        using var files = new RecoveryFileSet();
        try
        {
            await database.InitializeAsync();
            await using var recovery = new SqlRestoreDrill(database);
            NotificationScenario scenario;
            CookieContainer adminCookies;
            var visitorCookies = new CookieContainer();
            byte[] originalImageHash;
            string encrypted;
            Guid messageId;
            var eventId = Guid.CreateVersion7();
            await using (var original = new TestHttpsClient(database, settings: new Dictionary<string, string?>
            {
                ["FileStorage:Root"] = files.SourceImages,
                ["Security:KeyRingPath"] = files.SourceKeys
            }, ephemeralProtection: false))
            {
                scenario = await NotificationTestData.ReadyAsync(database, original.Factory);
                await NotificationTestData.ResolveAsync(original.Factory, scenario);
                await MerchantTestAccounts.LoginAsync(original.Client, scenario.Setup.Admin);
                adminCookies = original.Cookies;
                using var image = await original.Client.GetAsync($"/api/v1/admin/reports/{scenario.Report.Id}/attachment");
                Assert.Equal(HttpStatusCode.OK, image.StatusCode);
                originalImageHash = SHA256.HashData(await image.Content.ReadAsByteArrayAsync());
                using var visitor = original.CreateClient(visitorCookies);
                using (var initialized = await visitor.GetAsync("/api/v1/analytics/visitor"))
                    Assert.Equal(HttpStatusCode.NoContent, initialized.StatusCode);
                using (var captured = await visitor.PostBrowserJsonAsync("/api/v1/analytics/events",
                    new AnalyticsWrite(eventId, "ProductView", "Product", scenario.Setup.Product.Id)))
                    Assert.Equal(HttpStatusCode.NoContent, captured.StatusCode);
                await using var before = database.CreateContext();
                var message = await before.Set<OutboxMessage>().AsNoTracking().SingleAsync(value => value.Kind == ValidatedReportHandler.MessageKind);
                Assert.Equal(OutboxState.Pending, message.State);
                Assert.StartsWith("v1.", message.ProtectedPayload, StringComparison.Ordinal);
                encrypted = message.ProtectedPayload;
                messageId = message.Id;
            }
            var sourceCounts = await SqlRestoreDrill.TableCountsAsync(database.ConnectionString);
            await recovery.BackupAndRestoreAsync();
            Assert.Equal(sourceCounts, await SqlRestoreDrill.TableCountsAsync(database.ConnectionString));
            Assert.Equal(sourceCounts, await SqlRestoreDrill.TableCountsAsync(recovery.ConnectionString));
            files.RestoreFiles();
            await using (var restored = new TestHttpsClient(database, settings: new Dictionary<string, string?>
            {
                ["ConnectionStrings:Application"] = recovery.ConnectionString,
                ["FileStorage:Root"] = files.RestoredImages,
                ["Security:KeyRingPath"] = files.RestoredKeys
            }, ephemeralProtection: false))
            {
                await using (var configured = restored.Factory.Services.CreateAsyncScope())
                {
                    var actualDatabase = configured.ServiceProvider.GetRequiredService<HawalekDbContext>().Database.GetDbConnection().Database;
                    Assert.Equal(new SqlConnectionStringBuilder(recovery.ConnectionString).InitialCatalog, actualDatabase);
                }
                using var admin = restored.CreateClient(adminCookies);
                using (var privateImage = await admin.GetAsync($"/api/v1/admin/reports/{scenario.Report.Id}/attachment"))
                {
                    Assert.Equal(HttpStatusCode.OK, privateImage.StatusCode);
                    Assert.Equal("image/png", privateImage.Content.Headers.ContentType?.MediaType);
                    Assert.True(privateImage.Headers.CacheControl?.NoStore);
                    Assert.Equal(originalImageHash, SHA256.HashData(await privateImage.Content.ReadAsByteArrayAsync()));
                }
                using var visitor = restored.CreateClient(visitorCookies);
                using (var replay = await visitor.PostBrowserJsonAsync("/api/v1/analytics/events",
                    new AnalyticsWrite(eventId, "ProductView", "Product", scenario.Setup.Product.Id)))
                    Assert.Equal(HttpStatusCode.NoContent, replay.StatusCode);
                await using (var verify = recovery.CreateContext())
                {
                    Assert.Equal(1, await verify.Set<AnalyticsEvent>().CountAsync(value => value.TargetId == scenario.Setup.Product.Id && value.Anonymous));
                    Assert.Equal(2, await verify.Set<AuditEntry>().CountAsync(value => value.TargetKind == "Report" && value.TargetId == scenario.Report.Id));
                    var pending = await verify.Set<OutboxMessage>().AsNoTracking().SingleAsync(value => value.Id == messageId);
                    Assert.Equal(SHA256.HashData(Encoding.UTF8.GetBytes(encrypted)), SHA256.HashData(Encoding.UTF8.GetBytes(pending.ProtectedPayload)));
                    var wrongProtection = new PayloadProtection(TestIdentityConfiguration.Create(recovery.ConnectionString, TestIdentityConfiguration.NewKey()));
                    Assert.Throws<AuthenticationTagMismatchException>(() => wrongProtection.Unprotect<JsonElement>(pending.Kind, pending.ProtectedPayload));
                }
                for (var batch = 0; batch < 4; batch++)
                    await NotificationTestData.PumpAsync(restored.Factory);
                await using (var delivered = recovery.CreateContext())
                {
                    Assert.Equal(OutboxState.Sent, (await delivered.Set<OutboxMessage>().SingleAsync(value => value.Id == messageId)).State);
                    Assert.NotNull((await delivered.Set<ReportNotification>().SingleAsync(value => value.ReportId == scenario.Report.Id)).SmtpAcceptedAt);
                }
                var email = Assert.Single(await MailpitProbe.MessagesAsync(scenario.Setup.Owner.Email));
                Assert.Contains(scenario.Report.Id.ToString("N"), email);
                Assert.DoesNotContain("private-report-note", email);
                Assert.DoesNotContain(scenario.Customer.Email, email);
            }
            Console.WriteLine($"P09 restore drill: COPY_ONLY/CHECKSUM backup + VERIFYONLY + new independent restore + CHECKDB; tables={sourceCounts.Count}, rows={sourceCounts.Values.Sum()}; counts unchanged; TLS session, private PNG SHA256, protected visitor receipt and encrypted SMTP delivery recovered; wrong Outbox key rejected. Files/key ring restored separately. Source database unchanged by restore.");
        }
        finally
        {
            await database.DisposeAsync();
        }
    }
}
