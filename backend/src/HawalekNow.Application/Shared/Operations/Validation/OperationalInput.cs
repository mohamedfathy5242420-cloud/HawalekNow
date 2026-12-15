namespace HawalekNow.Application.Shared.Operations.Validation;

public static class OperationalInput
{
    public static bool State(string? value) => value is null or "Pending" or "Processing" or "Sent" or "Suppressed" or "Failed";
}
