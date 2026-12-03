namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed class StartedResponseProbe
{
    public TaskCompletionSource AllowFailure { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
}
