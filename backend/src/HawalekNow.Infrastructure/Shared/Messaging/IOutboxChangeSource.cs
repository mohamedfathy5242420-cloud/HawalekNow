using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Shared.Messaging;

public interface IOutboxChangeSource
{
    OutboxIntent? Capture(DbContext context);
}
