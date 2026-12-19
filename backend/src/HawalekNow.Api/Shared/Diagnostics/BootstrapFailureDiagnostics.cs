using System.Data.Common;
using System.Globalization;

namespace HawalekNow.Api.Shared.Diagnostics;

public static class BootstrapFailureDiagnostics
{
    public static string Describe(Exception error)
    {
        var codes = new List<string>();
        for (Exception? current = error; current is not null && codes.Count < 8; current = current.InnerException)
        {
            var category = current switch
            {
                DbException => "Database",
                TypeInitializationException => "Initialization",
                DllNotFoundException => "NativeLibrary",
                FileNotFoundException => "MissingFile",
                UnauthorizedAccessException => "FileAccess",
                IOException => "FileSystem",
                CultureNotFoundException => "Culture",
                PlatformNotSupportedException => "Platform",
                FormatException => "Format",
                ArgumentException => "Argument",
                InvalidOperationException => "InvalidOperation",
                AggregateException => "Aggregate",
                _ => "Unexpected"
            };
            var sql = current.GetType().FullName == "Microsoft.Data.SqlClient.SqlException" &&
                current.GetType().GetProperty("Number")?.GetValue(current) is int number
                ? ";SQL=" + number.ToString(CultureInfo.InvariantCulture)
                : "";
            codes.Add(category + "[HRESULT=0x" + current.HResult.ToString("X8", CultureInfo.InvariantCulture) + sql + "]");
        }
        return string.Join(" -> ", codes);
    }
}
