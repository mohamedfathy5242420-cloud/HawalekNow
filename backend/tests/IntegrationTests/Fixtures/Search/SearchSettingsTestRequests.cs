using System.Net.Http.Json;

namespace HawalekNow.IntegrationTests;

public static class SearchSettingsTestRequests
{
    public static async Task<HttpResponseMessage> PutAsync<T>(HttpClient client, T value)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/admin/search/settings")
        {
            Content = JsonContent.Create(value)
        };
        await BrowserRequests.AddCsrfAsync(client, request);
        return await client.SendAsync(request);
    }
}
