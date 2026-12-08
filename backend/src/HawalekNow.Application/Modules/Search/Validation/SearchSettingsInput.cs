using HawalekNow.Application.Modules.Search.Models;

namespace HawalekNow.Application.Modules.Search.Validation;

public static class SearchSettingsInput
{
    public static bool Valid(SearchSettingsWrite? value) => value is not null && SynonymInput.Version(value.RowVersion) &&
        !string.IsNullOrWhiteSpace(value.Reason) && value.Reason.Length <= 1000 && !value.Reason.Contains('\0');
}
