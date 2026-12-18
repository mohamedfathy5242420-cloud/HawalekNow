using System.Text.Json;
using HawalekNow.IntegrationTests.Fixtures.ApiFoundation;

namespace HawalekNow.IntegrationTests;

public sealed class OpenApiProblemTests
{
    [Fact]
    public async Task Every_documented_problem_response_matches_the_closed_runtime_contract()
    {
        await using var factory = new ApiFactory("Development");
        using var client = factory.CreateClient();
        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));
        var checkedResponses = 0;
        foreach (var path in document.RootElement.GetProperty("paths").EnumerateObject())
        {
            foreach (var operation in path.Value.EnumerateObject())
            {
                if (!operation.Value.TryGetProperty("responses", out var responses))
                    continue;
                foreach (var response in responses.EnumerateObject())
                {
                    if (!response.Value.TryGetProperty("content", out var content) ||
                        !content.TryGetProperty("application/problem+json", out var problem))
                        continue;
                    var schema = problem.GetProperty("schema");
                    Assert.False(schema.GetProperty("additionalProperties").GetBoolean());
                    Assert.Equal(new[] { "code", "correlationId", "status", "title", "type" },
                        schema.GetProperty("required").EnumerateArray().Select(value => value.GetString()).Order().ToArray());
                    Assert.Equal(5, schema.GetProperty("properties").EnumerateObject().Count());
                    checkedResponses++;
                }
            }
        }
        Assert.True(checkedResponses > 0);
    }
}
