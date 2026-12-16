namespace DotNetPerformanceLab.Workloads.Concurrency;

public static class CompletionWorkload
{
    public static int Complete(int input) => ParallelWorkload.Compute(input, rounds: 16);

    public static Task<int> CompletedTask(int input) => Task.FromResult(Complete(input));

    public static ValueTask<int> CompletedValueTask(int input) => ValueTask.FromResult(Complete(input));

    public static async Task<int> ScheduledTaskAsync(int input)
    {
        await Task.Yield();
        return Complete(input);
    }

    public static async ValueTask<int> ScheduledValueTaskAsync(int input)
    {
        await Task.Yield();
        return Complete(input);
    }

    public static async Task<int> AwaitCompletedTaskAsync(int input) =>
        await CompletedTask(input).ConfigureAwait(false);

    public static async Task<int> RunPipelineAsync(int input, int steps)
    {
        var result = input;
        for (var step = 0; step < steps; step++)
        {
            result = await ScheduledTaskAsync(result).ConfigureAwait(false);
        }

        return result;
    }

    public static async Task<int> AwaitPipelineAsync(int input, int steps) =>
        await RunPipelineAsync(input, steps).ConfigureAwait(false);

    public static async Task<int> SimulateIoAsync(int input, CancellationToken token)
    {
        await Task.Yield();
        token.ThrowIfCancellationRequested();
        return Complete(input);
    }

    public static Task<int> ScheduleCpuAsync(int input, CancellationToken token) =>
        Task.Run(() => ParallelWorkload.Compute(input, rounds: 1024, token), token);
}
