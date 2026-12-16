namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class ChannelWorkloadTests
{
    private static readonly TimeSpan Deadline = TimeSpan.FromSeconds(10);

    [Theory]
    [InlineData(null, 0)]
    [InlineData(1, 0)]
    [InlineData(null, 256)]
    [InlineData(8, 256)]
    public async Task ProducersAndConsumersCompleteEveryItemExactlyOnce(int? capacity, int count)
    {
        var input = Enumerable.Range(0, count).ToArray();
        var seen = new int[count];

        var result = await ChannelWorkload.RunAsync(input, capacity, Process).WaitAsync(Deadline);

        Assert.Equal(count, result.Count);
        Assert.Equal(input.Sum(value => (long)CompletionWorkload.Complete(value)), result.Sum);
        Assert.All(seen, visits => Assert.Equal(1, visits));

        ValueTask<int> Process(int value, CancellationToken token)
        {
            Interlocked.Increment(ref seen[value]);
            return ChannelWorkload.Process(value, token);
        }
    }

    [Fact]
    public async Task CancellationDrainsConsumersAndReleasesBoundedWriters()
    {
        using var cancellation = new CancellationTokenSource();
        var bothReadersBlocked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var consumersStarted = 0;
        var consumersStopped = 0;
        var input = Enumerable.Range(0, 256).ToArray();

        var run = ChannelWorkload.RunAsync(input, capacity: 1, ProcessAsync, cancellation.Token);
        try
        {
            await bothReadersBlocked.Task.WaitAsync(Deadline);
            Assert.Equal(ChannelWorkload.Consumers, Volatile.Read(ref consumersStarted));
            Assert.False(run.IsCompleted);
        }
        finally
        {
            await cancellation.CancelAsync();
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run.WaitAsync(Deadline));
        Assert.Equal(ChannelWorkload.Consumers, Volatile.Read(ref consumersStopped));

        async ValueTask<int> ProcessAsync(int value, CancellationToken token)
        {
            if (Interlocked.Increment(ref consumersStarted) == ChannelWorkload.Consumers)
            {
                bothReadersBlocked.TrySetResult();
            }

            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, token);
                return value;
            }
            finally
            {
                Interlocked.Increment(ref consumersStopped);
            }
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    public async Task ConsumerFailureStopsProducersAndSurfacesTheFailure(int? capacity)
    {
        var input = Enumerable.Range(0, 256).ToArray();

        var result = ChannelWorkload.RunAsync(input, capacity,
            static (_, _) => ValueTask.FromException<int>(new InvalidOperationException("test consumer failure")));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => result.WaitAsync(Deadline));

        Assert.Equal("test consumer failure", error.Message);
    }
}
