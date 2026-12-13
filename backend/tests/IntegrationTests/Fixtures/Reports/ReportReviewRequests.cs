using System.Net.Http.Json;

namespace HawalekNow.IntegrationTests.Fixtures.Reports;

public static class ReportReviewRequests
{
    public static async Task<HttpResponseMessage> PostReviewAsync(this HttpClient client, string route, string status,
        string rowVersion, string reason, Guid? actorId = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, route + "/review")
        {
            Content = JsonContent.Create(new { status, rowVersion, reason, actorId })
        };
        await BrowserRequests.AddCsrfAsync(client, request);
        return await client.SendAsync(request);
    }
}
