namespace DotNetPerformanceLab.Workloads.Concurrency;

public static class BatchSchedulingWorkload
{
    public static async Task<long> SequentialAsync(int[] input, Func<int, CancellationToken, Task<int>> operation,
        CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        long sum = 0;
        foreach (var value in input)
        {
            sum += await operation(value, token).ConfigureAwait(false);
        }

        return sum;
    }

    public static Task<long> ConcurrentAsync(int[] input, Func<int, CancellationToken, Task<int>> operation,
        CancellationToken token = default) =>
        SumConcurrentAsync(input, operation, gate: null, token);

    public static async Task<long> BoundedAsync(int[] input, Func<int, CancellationToken, Task<int>> operation,
        int concurrency, CancellationToken token = default)
    {
        using var gate = new SemaphoreSlim(concurrency, concurrency);
        return await SumConcurrentAsync(input, operation, gate, token).ConfigureAwait(false);
    }

    private static async Task<long> SumConcurrentAsync(int[] input, Func<int, CancellationToken, Task<int>> operation,
        SemaphoreSlim? gate, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var tasks = new Task<int>[input.Length];
        for (var index = 0; index < input.Length; index++)
        {
            tasks[index] = StartAsync(input[index], operation, gate, token);
        }

        var results = await Task.WhenAll(tasks).ConfigureAwait(false);
        return results.Sum(static result => (long)result);
    }

    private static async Task<int> StartAsync(int value, Func<int, CancellationToken, Task<int>> operation,
        SemaphoreSlim? gate, CancellationToken token)
    {
        if (gate is null)
        {
            return await operation(value, token).ConfigureAwait(false);
        }

        await gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            token.ThrowIfCancellationRequested();
            return await operation(value, token).ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
    }
}
