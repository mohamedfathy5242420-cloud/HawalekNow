using Hangfire;
using Hangfire.States;
using Hangfire.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.ProductPurge;

internal sealed class LoseCreateAcknowledgement(IBackgroundJobClient inner) : IBackgroundJobClient
{
    public string? CreatedId { get; private set; }

    public string Create(Job job, IState state)
    {
        CreatedId = inner.Create(job, state);
        throw new IOException("Test-only lost acknowledgement after real Hangfire job creation.");
    }

    public bool ChangeState(string jobId, IState state, string? expectedState) => inner.ChangeState(jobId, state, expectedState!);
}
