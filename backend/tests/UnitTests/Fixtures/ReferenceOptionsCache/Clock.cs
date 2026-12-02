using System.Collections.Immutable;
using HawalekNow.Application.Shared.Caching;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Infrastructure.Shared.Caching;

namespace HawalekNow.UnitTests.Fixtures.ReferenceOptionsCache;

internal sealed class Clock : TimeProvider
{
    public DateTimeOffset Now = DateTimeOffset.UtcNow;
    public override DateTimeOffset GetUtcNow() => Now;
}
