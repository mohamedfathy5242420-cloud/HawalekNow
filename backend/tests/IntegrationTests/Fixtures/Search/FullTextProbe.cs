using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public static class FullTextProbe
{
    public static async Task WaitAsync(HawalekDbContext context, string term, int expected)
    {
        var deadline = DateTime.UtcNow.AddSeconds(45);
        while (DateTime.UtcNow < deadline)
        {
            var count = await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM CONTAINSTABLE(search.Documents,SearchText,{term},LANGUAGE 0)").SingleAsync();
            if (count == expected)
                return;
            await Task.Delay(250);
        }
        Assert.Fail("Full Text population did not reach the expected committed test corpus within 45 seconds.");
    }
}
