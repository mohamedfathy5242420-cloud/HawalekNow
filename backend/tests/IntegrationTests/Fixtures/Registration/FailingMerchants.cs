using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.IntegrationTests.Fixtures.Registration;

internal sealed class FailingMerchants(HawalekDbContext context, FailureObservation observation) : IMerchantAccounts
{
    public async Task CreatePendingAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        observation.OwnerId = userId;
        await new MerchantAccounts(context).CreatePendingAsync(userId, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        throw new InvalidOperationException("test-only-failure-secret");
    }

    public Task<MerchantAccountInfo?> FindByOwnerAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult<MerchantAccountInfo?>(null);
    public Task RemoveIdentityProfileAsync(Guid userId, CancellationToken cancellationToken = default) => throw new InvalidOperationException("Unused test operation.");
}
