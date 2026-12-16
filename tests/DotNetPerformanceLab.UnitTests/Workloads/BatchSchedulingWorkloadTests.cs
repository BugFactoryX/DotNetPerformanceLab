namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class BatchSchedulingWorkloadTests
{
    private static readonly TimeSpan Deadline = TimeSpan.FromSeconds(10);

    [Theory]
    [InlineData(0, false)]
    [InlineData(16, false)]
    [InlineData(64, true)]
    public async Task SchedulingStrategiesProcessTheSameItems(int size, bool cpu)
    {
        var input = ParallelWorkload.CreateInput(size);
        Func<int, CancellationToken, Task<int>> operation = cpu
            ? CompletionWorkload.ScheduleCpuAsync
            : CompletionWorkload.SimulateIoAsync;
        var expected = input.Sum(value => (long)(cpu ? ParallelWorkload.Compute(value, 1024) : CompletionWorkload.Complete(value)));

        Assert.Equal(expected, await BatchSchedulingWorkload.SequentialAsync(input, operation));
        Assert.Equal(expected, await BatchSchedulingWorkload.ConcurrentAsync(input, operation));
        Assert.Equal(expected, await BatchSchedulingWorkload.BoundedAsync(input, operation, concurrency: 4));
    }

    [Fact]
    public async Task BoundedSchedulingWaitsForAPermitAndDrainsActiveWorkersOnCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var twoActive = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var started = 0;
        var stopped = 0;
        var batch = BatchSchedulingWorkload.BoundedAsync(ParallelWorkload.CreateInput(32), ProcessAsync,
            concurrency: 2, cancellation.Token);

        try
        {
            await twoActive.Task.WaitAsync(Deadline);
            Assert.Equal(2, Volatile.Read(ref started));
            Assert.False(batch.IsCompleted);
        }
        finally
        {
            await cancellation.CancelAsync();
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => batch.WaitAsync(Deadline));
        Assert.Equal(2, Volatile.Read(ref stopped));

        async Task<int> ProcessAsync(int input, CancellationToken token)
        {
            if (Interlocked.Increment(ref started) == 2)
            {
                twoActive.TrySetResult();
            }

            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, token);
                return input;
            }
            finally
            {
                Interlocked.Increment(ref stopped);
            }
        }
    }
}
