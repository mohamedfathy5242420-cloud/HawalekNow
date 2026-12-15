using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.Operations;

public static class AdminOperationsTestData
{
    public static IdentityApiFactory Factory(SqlDatabase database, RejectRecoveryCommit? failure = null) => new(database, configure: services =>
    {
        services.AddOutboxHandler<RecoverableOutboxHandler>("test.recoverable.v1", supportsRecovery: true);
        if (failure is not null)
            services.AddDbContext<HawalekDbContext>(options => options.AddInterceptors(failure));
    });

    public static async Task<OutboxMessage> FailedAsync(SqlDatabase database, string kind = "test.recoverable.v1", string payload = "encrypted-test-fixture")
    {
        await using var context = database.CreateContext();
        var message = new OutboxMessage
        {
            Kind = kind,
            ProtectedPayload = payload,
            State = OutboxState.Failed,
            Attempts = 10,
            LastFailureCode = "delivery.failed",
            CreatedAt = DateTimeOffset.UtcNow,
            NextAttemptAt = DateTimeOffset.UtcNow
        };
        context.Add(message);
        await context.SaveChangesAsync();
        return message;
    }

    public static async Task<Result> RetryAsync(IdentityApiFactory factory, Guid actor, Guid message, OutboxRetryWrite value)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IAdminOperations>().RetryAsync(actor, message, value, default);
    }

    public static async Task<Result<AdminOperationsDto>> GetAsync(IdentityApiFactory factory, Guid actor)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IAdminOperations>().GetAsync(actor, default);
    }
}
