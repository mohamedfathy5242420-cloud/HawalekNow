using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record MerchantPage<T>(ImmutableArray<T> Items, int Page, int PageSize, bool HasMore);
