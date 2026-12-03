using System.Net;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.ProductAccountLifecycle;

internal sealed class FailAfterAccountCascade(Guid ownerId, Guid productId) : SaveChangesInterceptor
{
    public bool SawCascadeAuditAndIntents { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        if (!await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == productId && value.Operation == "Product.AccountPurge", cancellationToken))
            return result;
        SawCascadeAuditAndIntents = context.Database.CurrentTransaction is not null && !await context.Set<Product>().AnyAsync(value => value.Id == productId, cancellationToken) && !await context.Set<ApplicationUser>().AnyAsync(value => value.Id == ownerId, cancellationToken) && await context.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName && value.SubjectId == ownerId, cancellationToken) == 2;
        throw new DbUpdateException("Test-only failure after real account/product cascade and image-intent SQL.");
    }
}
