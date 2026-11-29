namespace HawalekNow.Domain.Modules.Catalog;

public enum ProductStatus { Draft = 1, Published = 2 }
public sealed record ProductPublicationFacts(bool CategoryValid, int ListingCount, bool AllListingsValid);

public sealed class Product
{
    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string Name { get; private set; } = "";
    public string Details { get; private set; } = "";
    public string? Notes { get; private set; }
    public ProductStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset LastUpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    private readonly List<ProductImage> images = [];
    public IReadOnlyCollection<ProductImage> Images => images.AsReadOnly();
    private Product() { }

    public static Product Create(Guid storeId, ProductText text, Guid? categoryId, DateTimeOffset now)
    {
        if (storeId == Guid.Empty) throw new ArgumentException("A store is required.", nameof(storeId));
        var product = new Product { Id = Guid.CreateVersion7(), StoreId = storeId, Status = ProductStatus.Draft, CreatedAt = now.ToUniversalTime() };
        product.Update(text, categoryId, now);
        return product;
    }

    public void Update(ProductText text, Guid? categoryId, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (categoryId == Guid.Empty) throw new ArgumentException("An empty category is invalid.", nameof(categoryId));
        if (Status == ProductStatus.Published && categoryId is null) throw new InvalidOperationException("A published product requires a category.");
        Name = text.Name; Details = text.Details; Notes = text.Notes; CategoryId = categoryId;
        LastUpdatedAt = now.ToUniversalTime();
    }

    public bool ContentReady(ProductPublicationFacts facts) => CategoryId is not null && images.Count is >= 1 and <= 5 &&
        images.Count(value => value.IsPrimary) == 1 && facts.CategoryValid && facts.ListingCount > 0 && facts.AllListingsValid;

    public bool TryPublish(bool storeEligible, ProductPublicationFacts facts, DateTimeOffset now)
    {
        if (!storeEligible || !ContentReady(facts)) return false;
        Status = ProductStatus.Published; LastUpdatedAt = now.ToUniversalTime(); return true;
    }

    public void MoveToDraft(DateTimeOffset now) { Status = ProductStatus.Draft; LastUpdatedAt = now.ToUniversalTime(); }
    public void MarkUpdated(DateTimeOffset now) => LastUpdatedAt = now.ToUniversalTime();

    public ProductImage AddImage(ImageVariant display, ImageVariant thumbnail, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(display); ArgumentNullException.ThrowIfNull(thumbnail);
        if (images.Count >= 5) throw new InvalidOperationException("A product has at most five images.");
        if (display.Key == thumbnail.Key || images.Any(image => image.DisplayKey == display.Key || image.ThumbnailKey == display.Key || image.DisplayKey == thumbnail.Key || image.ThumbnailKey == thumbnail.Key))
            throw new ArgumentException("Each image variant requires its own generated key.");
        var position = Enumerable.Range(1, 5).First(value => images.All(image => image.Position != value));
        var image = ProductImage.Create(Id, display, thumbnail, position, images.Count == 0, now);
        images.Add(image); LastUpdatedAt = now.ToUniversalTime(); return image;
    }

    public bool RemoveImage(Guid imageId, DateTimeOffset now)
    {
        var image = images.SingleOrDefault(value => value.Id == imageId);
        if (image is null) return false;
        if (Status == ProductStatus.Published && images.Count == 1) return false;
        images.Remove(image);
        if (image.IsPrimary && images.Count > 0) images.MinBy(value => value.Position)!.SetPrimary(true);
        LastUpdatedAt = now.ToUniversalTime(); return true;
    }

    public bool SelectPrimaryImage(Guid imageId, DateTimeOffset now)
    {
        if (images.All(value => value.Id != imageId)) return false;
        foreach (var image in images) image.SetPrimary(image.Id == imageId);
        LastUpdatedAt = now.ToUniversalTime(); return true;
    }
}

public sealed record ProductText
{
    public string Name { get; }
    public string Details { get; }
    public string? Notes { get; }
    private ProductText(string name, string details, string? notes) => (Name, Details, Notes) = (name, details, notes);
    public static bool TryCreate(string? name, string? details, string? notes, out ProductText? text)
    {
        text = null; name = name?.Trim(); details = details?.Trim(); notes = notes?.Trim();
        if (!Valid(name, 200, false) || !Valid(details, 4000, true) || notes?.Length > 2000 || notes?.Any(ForbiddenControl) == true) return false;
        text = new(name!, details!, string.IsNullOrEmpty(notes) ? null : notes); return true;
    }
    private static bool Valid(string? value, int maximum, bool multiline) => !string.IsNullOrWhiteSpace(value) && value.Length <= maximum &&
        !value.Any(character => multiline ? ForbiddenControl(character) : char.IsControl(character));
    private static bool ForbiddenControl(char character) => char.IsControl(character) && character is not ('\r' or '\n' or '\t');
}
