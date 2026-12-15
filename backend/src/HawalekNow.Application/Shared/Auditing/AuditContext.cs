namespace HawalekNow.Application.Shared.Auditing;

// Scoped trusted HTTP actor. Background use cases retain their explicit audit actor.
public sealed class AuditContext
{
    public Guid? AdminId { get; private set; }
    public void InitializeAdmin(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("An audit actor is required.", nameof(id));
        AdminId = id;
    }
}
