using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Reports;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Reports;

public static class ReportTestData
{
    public static HawalekDbContext Context(SqlDatabase database, IInterceptor interceptor) =>
        new(new DbContextOptionsBuilder<HawalekDbContext>().UseSqlServer(database.ConnectionString,
            sql => sql.UseNetTopologySuite()).AddInterceptors(interceptor).Options);

    public static ReportService Service(SqlDatabase database, HawalekDbContext context, IFileStorage files, TimeProvider? time = null)
    {
        var clock = time ?? TimeProvider.System;
        var cleanup = new StoredImageCleanup(context, files, new StoredFileLock(context),
            [new StoreImageReferences(context), new ProductImageReferences(context), new ReportAttachmentReferences(context)]);
        return new(context, new AccountAccess(context, new IdentityStateLock(context)),
            new ProductInteractions(ProductPublicationTestData.Service(context, clock)),
            new StoreInteractions(context, StoreTestData.Service(database, context, files, clock)),
            files, new StoredFileLock(context), cleanup, clock);
    }

    public static async Task<HttpResponseMessage> CreateAsync(HttpClient client, Guid targetId, string reason = "WrongPrice",
        byte[]? image = null, string? note = null, int count = 1, string kind = "products", Guid? actorId = null)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(reason), "reason");
        if (note is not null)
            form.Add(new StringContent(note), "note");
        if (actorId is not null)
            form.Add(new StringContent(actorId.Value.ToString()), "actorId");
        if (image is not null)
            for (var index = 0; index < count; index++)
                form.Add(new ByteArrayContent(image), "file", "untrusted-name.png");
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/reports/{kind}/{targetId}") { Content = form };
        await BrowserRequests.AddCsrfAsync(client, request);
        return await client.SendAsync(request);
    }
}
