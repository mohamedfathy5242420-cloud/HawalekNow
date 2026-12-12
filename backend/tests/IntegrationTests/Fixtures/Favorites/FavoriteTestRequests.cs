namespace HawalekNow.IntegrationTests.Fixtures.Favorites;

public static class FavoriteTestRequests
{
    public static async Task<HttpResponseMessage> SaveAsync(HttpClient client, string route)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, route);
        await BrowserRequests.AddCsrfAsync(client, request);
        return await client.SendAsync(request);
    }
}
