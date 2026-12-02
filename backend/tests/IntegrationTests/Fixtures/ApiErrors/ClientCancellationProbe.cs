namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed class ClientCancellationProbe
{
    public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public TaskCompletionSource Ended { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
}
