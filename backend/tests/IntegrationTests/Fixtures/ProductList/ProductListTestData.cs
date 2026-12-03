using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.IntegrationTests.Fixtures.ProductList;

internal static class ProductListTestData
{
    internal static async Task<Product[]> DraftsAsync(SqlDatabase database, Guid storeId, int count, DateTimeOffset createdAt)
    {
        Assert.True(ProductText.TryCreate("منتج قائمة", "تفاصيل لا تحتاجها القائمة", null, out var text));
        var products = Enumerable.Range(0, count).Select(_ => Product.Create(storeId, text!, null, createdAt)).ToArray();
        await using var context = database.CreateContext();
        context.AddRange(products);
        await context.SaveChangesAsync();
        return products;
    }
}
