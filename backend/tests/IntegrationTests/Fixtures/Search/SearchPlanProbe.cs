using System.Xml.Linq;
using System.Data;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;

namespace HawalekNow.IntegrationTests;

public static class SearchPlanProbe
{
    public static async Task<object> CaptureAsync(string connectionString, SearchCommandCapture capture, string name, string? directory)
    {
        await using var connection = new SqlConnection(connectionString);
        var messages = new List<string>();
        connection.InfoMessage += (_, args) => messages.Add(args.Message);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead);
        await using var command = connection.CreateCommand();
        command.Transaction = (SqlTransaction)transaction;
        command.CommandText = "SET STATISTICS IO ON; SET STATISTICS XML ON;\n" + capture.Sql + "\nSET STATISTICS XML OFF; SET STATISTICS IO OFF;";
        foreach (var parameter in capture.Parameters)
            command.Parameters.Add((SqlParameter)((ICloneable)parameter).Clone());
        string? xml = null;
        var resultShapes = new List<string>();
        await using (var reader = await command.ExecuteReaderAsync())
        {
            do
            {
                resultShapes.Add(string.Join(",", Enumerable.Range(0, reader.FieldCount).Select(index => reader.GetName(index) + ":" + reader.GetDataTypeName(index))));
                if (reader.FieldCount == 1)
                {
                    while (await reader.ReadAsync())
                    {
                        var value = reader.GetValue(0);
                        var candidate = value is SqlXml sqlXml ? sqlXml.Value : Convert.ToString(value);
                        if (candidate?.Contains("<ShowPlanXML", StringComparison.Ordinal) == true)
                            xml = candidate;
                    }
                }
                else
                {
                    while (await reader.ReadAsync()) { }
                }
            } while (await reader.NextResultAsync());
        }
        Assert.True(xml is not null, "Actual plan XML missing; result shapes: " + string.Join(" | ", resultShapes));
        await transaction.CommitAsync();
        var document = XDocument.Parse(xml);
        XNamespace ns = "http://schemas.microsoft.com/sqlserver/2004/07/showplan";
        var operators = document.Descendants(ns + "RelOp").Select(value => value.Attribute("PhysicalOp")?.Value).OfType<string>()
            .GroupBy(value => value).ToDictionary(group => group.Key, group => group.Count());
        var indexes = document.Descendants(ns + "Object").Select(value => value.Attribute("Index")?.Value).OfType<string>().Distinct().Order().ToArray();
        var runtime = document.Descendants(ns + "RunTimeCountersPerThread").ToArray();
        Assert.NotEmpty(runtime);
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
            // Keep the actual operators/counters while excluding captured parameter values.
            foreach (var attribute in document.Descendants().Attributes()
                         .Where(value => value.Name.LocalName is "ParameterCompiledValue" or "ParameterRuntimeValue").ToArray())
                attribute.Remove();
            await File.WriteAllTextAsync(Path.Combine(directory, name + ".sqlplan"), document.ToString());
            await File.WriteAllLinesAsync(Path.Combine(directory, name + "-io.txt"), messages);
        }
        return new { name, actualRuntimeCounters = runtime.Length, operators, indexes };
    }
}
