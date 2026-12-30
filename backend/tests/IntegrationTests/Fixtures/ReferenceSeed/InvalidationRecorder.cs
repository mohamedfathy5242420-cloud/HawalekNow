using System.Collections.Concurrent;
using HawalekNow.Application.Shared.Caching;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Infrastructure.Shared.Caching;

namespace HawalekNow.IntegrationTests.Fixtures.ReferenceSeed;

// Records invalidations directly. A cached entry lives 60 seconds of real time, so its
// survival cannot prove anything after a seed that takes longer on a busy machine.
internal sealed class InvalidationRecorder : IReferenceOptionsCache, IDisposable
{
    private readonly ReferenceOptionsCache inner = new(TimeProvider.System);
    public ConcurrentQueue<ReferenceDataFamily> Families { get; } = new();

    public Task<Result<ReferencePageSnapshot>> GetAsync(ReferenceOptionsKey key, Func<CancellationToken, Task<Result<ReferencePageSnapshot>>> load, CancellationToken cancellationToken) =>
        inner.GetAsync(key, load, cancellationToken);

    public void Invalidate(ReferenceDataFamily family)
    {
        Families.Enqueue(family);
        inner.Invalidate(family);
    }

    public void Dispose() => inner.Dispose();
}
