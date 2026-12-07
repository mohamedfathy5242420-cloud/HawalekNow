namespace HawalekNow.Domain.Modules.Search;

public sealed class SearchSettings
{
    // Stable v7 identifier for the singleton resource, also used by the audit trail.
    public static readonly Guid SingletonId = new("01a25192-4b5b-7872-889a-a347fe917497");
    public Guid Id { get; private set; } = SingletonId;
    public bool ShowUnavailable { get; private set; } = true;
    public byte[] RowVersion { get; private set; } = [];

    private SearchSettings()
    {
    }

    public void SetShowUnavailable(bool value) => ShowUnavailable = value;
}
