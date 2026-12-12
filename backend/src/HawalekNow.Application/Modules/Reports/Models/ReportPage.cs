using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Reports.Models;

public sealed record ReportPage(ImmutableArray<AdminReportDto> Items, int Page, int PageSize, bool HasMore);
