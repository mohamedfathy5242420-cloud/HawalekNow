using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;

namespace HawalekNow.IntegrationTests;

public static class ProductImageTestData
{
    public static ProductImageService Service(SqlDatabase database, HawalekDbContext context, IFileStorage files, TimeProvider? time = null)
    {
        var clock = time ?? TimeProvider.System;
        return new(context, ProductPublicationTestData.Service(context, clock), files, new StoredFileLock(context), StoreTestData.ImageCleanup(context, files),
            new StoredImageDeletionIntents(new OutboxWriter(context, clock), new PayloadProtection(TestIdentityConfiguration.Create(database.ConnectionString, database.IdentifierKey))), clock);
    }
}
