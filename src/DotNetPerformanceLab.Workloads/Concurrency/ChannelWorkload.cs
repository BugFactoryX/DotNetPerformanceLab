namespace DotNetPerformanceLab.Workloads.Concurrency;

public static class ChannelWorkload
{
    public const int Producers = 2;
    public const int Consumers = 2;
    public const int MaxItems = 4096;

    public static ValueTask<int> Process(int value, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        return ValueTask.FromResult(CompletionWorkload.Complete(value));
    }

    public static async Task<ChannelBatchResult> RunAsync(int[] input, int? capacity,
        Func<int, CancellationToken, ValueTask<int>> process, CancellationToken token = default)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(input.Length, MaxItems);
        if (capacity is { } limit)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(limit, MaxItems);
        }

        token.ThrowIfCancellationRequested();
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        var channel = capacity is { } bound
            ? Channel.CreateBounded<int>(new BoundedChannelOptions(bound) { FullMode = BoundedChannelFullMode.Wait })
            : Channel.CreateUnbounded<int>();

        var readers = new Task<ChannelBatchResult>[Consumers];
        for (var index = 0; index < readers.Length; index++)
        {
            readers[index] = ConsumeAsync(channel.Reader, process, stop);
        }

        var writers = new Task[Producers];
        for (var index = 0; index < writers.Length; index++)
        {
            writers[index] = ProduceAsync(channel.Writer, input, index, stop);
        }

        var completion = CompleteWriterAsync(channel.Writer, writers);
        var readBatch = Task.WhenAll(readers);
        await Task.WhenAll(completion, readBatch).ConfigureAwait(false);

        var observations = await readBatch.ConfigureAwait(false);
        return new ChannelBatchResult(observations.Sum(static result => result.Count),
            observations.Sum(static result => result.Sum));
    }

    private static async Task ProduceAsync(ChannelWriter<int> writer, int[] input, int offset,
        CancellationTokenSource stop)
    {
        try
        {
            await Task.Yield();
            for (var index = offset; index < input.Length; index += Producers)
            {
                await writer.WriteAsync(input[index], stop.Token).ConfigureAwait(false);
            }
        }
        catch
        {
            stop.Cancel();
            throw;
        }
    }

    private static async Task<ChannelBatchResult> ConsumeAsync(ChannelReader<int> reader,
        Func<int, CancellationToken, ValueTask<int>> process, CancellationTokenSource stop)
    {
        try
        {
            var count = 0;
            long sum = 0;
            await foreach (var value in reader.ReadAllAsync(stop.Token).ConfigureAwait(false))
            {
                sum += await process(value, stop.Token).ConfigureAwait(false);
                count++;
            }

            return new ChannelBatchResult(count, sum);
        }
        catch
        {
            stop.Cancel();
            throw;
        }
    }

    private static async Task CompleteWriterAsync(ChannelWriter<int> writer, Task[] producers)
    {
        try
        {
            await Task.WhenAll(producers).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            writer.Complete(exception);
            throw;
        }

        writer.Complete();
    }
}
