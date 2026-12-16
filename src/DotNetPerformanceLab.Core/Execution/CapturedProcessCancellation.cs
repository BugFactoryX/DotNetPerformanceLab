namespace DotNetPerformanceLab.Core.Execution;

internal sealed class CapturedProcessCancellation(string output, string error, CancellationToken token)
    : OperationCanceledException(token)
{
    public string Output { get; } = output;

    public string Error { get; } = error;
}
