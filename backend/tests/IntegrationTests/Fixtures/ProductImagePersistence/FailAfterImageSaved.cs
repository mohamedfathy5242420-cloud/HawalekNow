using System.Data.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.ProductImagePersistence;

internal sealed class FailAfterImageSaved : SaveChangesInterceptor
{
    public ProductImage? Image { get; private set; }
    public bool SawMetadataAndAudit { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        Image = context.ChangeTracker.Entries<ProductImage>().SingleOrDefault()?.Entity;
        if (Image is null)
            return result;
        SawMetadataAndAudit = context.Database.CurrentTransaction is not null && await context.Set<ProductImage>().AsNoTracking().AnyAsync(value => value.Id == Image.Id, cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == Image.ProductId && value.Operation == "Product.Image.Add", cancellationToken);
        throw new IOException("Test-only failure after SQL save.");
    }
}
