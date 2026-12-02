using System.Data.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ProductTrashConcurrency;

internal sealed class HoldAfterRestoreSave(Guid id) : SaveChangesInterceptor
{
    public TaskCompletionSource Saved { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        Assert.True(await context.Set<Product>().AnyAsync(value => value.Id == id && value.DeletedAt == null, cancellationToken));
        Assert.True(await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == "Product.Restore", cancellationToken));
        Saved.TrySetResult();
        await Release.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
        return result;
    }
}
