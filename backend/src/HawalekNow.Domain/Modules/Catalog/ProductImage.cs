namespace HawalekNow.Domain.Modules.Catalog;

public sealed record ImageVariant
{
    public string Key { get; }
    public int Width { get; }
    public int Height { get; }
    public long Length { get; }
    public ImageVariant(string key, int width, int height, long length)
    {
        if (key is null || key.Length != 32 || key.Any(character => character is not (>= '0' and <= '9' or >= 'a' and <= 'f')) || width <= 0 || height <= 0 || length <= 0)
            throw new ArgumentException("A generated key and positive image measurements are required.");
        (Key, Width, Height, Length) = (key, width, height, length);
    }
}

public sealed class ProductImage
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string DisplayKey { get; private set; } = "";
    public int DisplayWidth { get; private set; }
    public int DisplayHeight { get; private set; }
    public long DisplayLength { get; private set; }
    public string ThumbnailKey { get; private set; } = "";
    public int ThumbnailWidth { get; private set; }
    public int ThumbnailHeight { get; private set; }
    public long ThumbnailLength { get; private set; }
    public int Position { get; private set; }
    public bool IsPrimary { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    private ProductImage() { }
    internal static ProductImage Create(Guid productId, ImageVariant display, ImageVariant thumbnail, int position, bool primary, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(),
        ProductId = productId,
        Position = position,
        IsPrimary = primary,
        CreatedAt = now.ToUniversalTime(),
        DisplayKey = display.Key,
        DisplayWidth = display.Width,
        DisplayHeight = display.Height,
        DisplayLength = display.Length,
        ThumbnailKey = thumbnail.Key,
        ThumbnailWidth = thumbnail.Width,
        ThumbnailHeight = thumbnail.Height,
        ThumbnailLength = thumbnail.Length
    };
    internal void SetPrimary(bool primary) => IsPrimary = primary;
}
