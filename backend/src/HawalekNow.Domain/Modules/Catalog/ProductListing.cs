namespace HawalekNow.Domain.Modules.Catalog;

public enum ProductAvailability
{
    Available = 1,
    Limited = 2,
    Unavailable = 3
}

public sealed class ProductListing
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid StoreId { get; private set; }
    public Guid BranchId { get; private set; }
    public decimal Price { get; private set; }
    public ProductAvailability Availability { get; private set; }
    public DateTimeOffset LastUpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    private ProductListing()
    {
    }

    public static ProductListing Create(Guid productId, Guid storeId, Guid branchId, decimal price, ProductAvailability availability, DateTimeOffset now)
    {
        if (productId == Guid.Empty || storeId == Guid.Empty || branchId == Guid.Empty)
            throw new ArgumentException("Product, store and branch are required.");
        var listing = new ProductListing
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            StoreId = storeId,
            BranchId = branchId
        };
        listing.Update(price, availability, now);
        return listing;
    }

    public void Update(decimal price, ProductAvailability availability, DateTimeOffset now)
    {
        if (price < 0 || price > 9999999999999999.99m || decimal.Round(price, 2) != price)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be nonnegative with at most two decimal places.");
        if (!Enum.IsDefined(availability))
            throw new ArgumentOutOfRangeException(nameof(availability));
        Price = price;
        Availability = availability;
        LastUpdatedAt = now.ToUniversalTime();
    }
}
