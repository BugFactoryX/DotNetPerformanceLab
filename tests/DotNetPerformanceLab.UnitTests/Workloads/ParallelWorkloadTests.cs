namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class ParallelWorkloadTests
{
    [Theory]
    [InlineData(0, 2)]
    [InlineData(16, 2)]
    [InlineData(512, 4)]
    public void ParallelCpuPathsProduceTheSameResult(int size, int degree)
    {
        var input = ParallelWorkload.CreateInput(size);
        var expected = input.Sum(value => (long)ParallelWorkload.Compute(value, rounds: 256));

        Assert.Equal(expected, ParallelWorkload.Sequential(input, rounds: 256));
        Assert.Equal(expected, ParallelWorkload.ParallelForEach(input, rounds: 256, degree));
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(16, 2)]
    [InlineData(64, 4)]
    public async Task ParallelAsyncPathsProduceTheSameResult(int size, int degree)
    {
        var input = ParallelWorkload.CreateInput(size);
        var expected = input.Sum(value => (long)CompletionWorkload.Complete(value));

        Assert.Equal(expected, await ParallelWorkload.SequentialAsync(input));
        Assert.Equal(expected, await ParallelWorkload.ParallelForEachAsync(input, degree));
    }

    [Fact]
    public async Task AlreadyCancelledParallelAsyncBatchesStopBeforeProcessing()
    {
        var cancelled = new CancellationToken(canceled: true);
        var input = ParallelWorkload.CreateInput(64);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ParallelWorkload.SequentialAsync(input, cancelled));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ParallelWorkload.ParallelForEachAsync(input, 4, cancelled));
    }
}
