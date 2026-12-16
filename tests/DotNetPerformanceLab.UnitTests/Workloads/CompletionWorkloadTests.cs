namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class CompletionWorkloadTests
{
    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    public async Task SynchronousCompletionPathsAreCompleteAndReturnTheSameValue(int input)
    {
        var expected = CompletionWorkload.Complete(input);
        var task = CompletionWorkload.CompletedTask(input);
        var valueTask = CompletionWorkload.CompletedValueTask(input);
        var wrapped = CompletionWorkload.AwaitCompletedTaskAsync(input);

        Assert.True(task.IsCompletedSuccessfully);
        Assert.True(valueTask.IsCompletedSuccessfully);
        Assert.True(wrapped.IsCompletedSuccessfully);
        Assert.Equal(expected, await task);
        Assert.Equal(expected, await valueTask);
        Assert.Equal(expected, await wrapped);
    }

    [Fact]
    public async Task ScheduledVariantsSuspendUntilTheirPostedContinuationRuns()
    {
        const int input = 16;
        var context = new QueuedContext();
        var previous = SynchronizationContext.Current;
        Task<int> task;
        ValueTask<int> valueTask;
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            task = CompletionWorkload.ScheduledTaskAsync(input);
            valueTask = CompletionWorkload.ScheduledValueTaskAsync(input);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }

        Assert.False(task.IsCompleted);
        Assert.False(valueTask.IsCompleted);
        Assert.Equal(2, context.Pending);

        context.RunContinuations();

        Assert.Equal(CompletionWorkload.Complete(input), await task);
        Assert.Equal(CompletionWorkload.Complete(input), await valueTask);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public async Task PipelineWrappersReturnTheResultOfEveryStage(int steps)
    {
        const int input = 53;
        var expected = input;
        for (var step = 0; step < steps; step++)
        {
            expected = CompletionWorkload.Complete(expected);
        }

        Assert.Equal(expected, await CompletionWorkload.RunPipelineAsync(input, steps));
        Assert.Equal(expected, await CompletionWorkload.AwaitPipelineAsync(input, steps));
    }

    private sealed class QueuedContext : SynchronizationContext
    {
        private readonly Queue<(SendOrPostCallback Callback, object? State)> _pending = new();

        public int Pending => _pending.Count;

        public override void Post(SendOrPostCallback callback, object? state) => _pending.Enqueue((callback, state));

        public void RunContinuations()
        {
            while (_pending.TryDequeue(out var item))
            {
                item.Callback(item.State);
            }
        }
    }
}
