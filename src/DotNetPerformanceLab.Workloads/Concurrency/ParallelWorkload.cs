namespace DotNetPerformanceLab.Workloads.Concurrency;

public static class ParallelWorkload
{
    public static int[] CreateInput(int size) =>
        Enumerable.Range(0, size).Select(static index => (index * 17 + 3) & 4095).ToArray();

    public static int Compute(int input, int rounds, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var value = (uint)input;
        for (var round = 0; round < rounds; round++)
        {
            value ^= value >> 16;
            value = unchecked(value * 0x7feb352dU + (uint)round + 1U);
        }

        return (int)(value & 0x7fffffffU);
    }

    public static long Sequential(int[] input, int rounds)
    {
        var results = new int[input.Length];
        for (var index = 0; index < input.Length; index++)
        {
            results[index] = Compute(input[index], rounds);
        }

        return results.Sum(static value => (long)value);
    }

    public static long ParallelForEach(int[] input, int rounds, int degree)
    {
        var results = new int[input.Length];
        var options = new ParallelOptions { MaxDegreeOfParallelism = degree };
        var loop = Parallel.ForEach(Enumerable.Range(0, input.Length), options,
            index => results[index] = Compute(input[index], rounds));
        if (!loop.IsCompleted)
        {
            throw new InvalidOperationException("The parallel CPU batch did not complete.");
        }

        return results.Sum(static value => (long)value);
    }

    public static async Task<long> SequentialAsync(int[] input, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var results = new int[input.Length];
        for (var index = 0; index < input.Length; index++)
        {
            results[index] = await CompletionWorkload.SimulateIoAsync(input[index], token).ConfigureAwait(false);
        }

        return results.Sum(static value => (long)value);
    }

    public static async Task<long> ParallelForEachAsync(int[] input, int degree, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var results = new int[input.Length];
        var options = new ParallelOptions { MaxDegreeOfParallelism = degree, CancellationToken = token };
        await Parallel.ForEachAsync(Enumerable.Range(0, input.Length), options, async (index, cancellation) =>
        {
            results[index] = await CompletionWorkload.SimulateIoAsync(input[index], cancellation).ConfigureAwait(false);
        }).ConfigureAwait(false);

        return results.Sum(static value => (long)value);
    }
}
