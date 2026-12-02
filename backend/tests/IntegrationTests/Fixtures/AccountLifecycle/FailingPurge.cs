using System.Net;
using Hangfire;
using Hangfire.States;
using HawalekNow.Api.Modules.Identity;
using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.IntegrationTests.Fixtures.AccountLifecycle;

internal sealed class FailingPurge(HawalekDbContext context, PurgeObservation observation) : IMerchantAccounts
{
    public Task CreatePendingAsync(Guid userId, CancellationToken cancellationToken = default) => throw new InvalidOperationException("Unused test operation.");
    public Task<MerchantAccountInfo?> FindByOwnerAsync(Guid userId, CancellationToken cancellationToken = default) => new MerchantAccounts(context).FindByOwnerAsync(userId, cancellationToken);
    public async Task RemoveIdentityProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await new MerchantAccounts(context).RemoveIdentityProfileAsync(userId, cancellationToken);
        observation.DeletedInsideTransaction = !await context.Set<MerchantAccount>().AnyAsync(value => value.UserId == userId, cancellationToken);
        throw new InvalidOperationException("test-only-sensitive-purge-failure");
    }
}
