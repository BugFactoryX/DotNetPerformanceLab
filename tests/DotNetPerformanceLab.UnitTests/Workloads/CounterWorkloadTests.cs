namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class CounterWorkloadTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(128, true)]
    [InlineData(4096, false)]
    [InlineData(4096, true)]
    public void BothSynchronizersApplyEveryUpdate(int updates, bool shared)
    {
        var expected = updates * CounterWorkload.Workers;
        for (var repeat = 0; repeat < 4; repeat++)
        {
            Assert.Equal(expected, CounterWorkload.CountWithLock(updates, shared));
            Assert.Equal(expected, CounterWorkload.CountWithInterlocked(updates, shared));
        }
    }

    [Fact]
    public async Task ConcurrentCounterBatchesKeepTheirStateSeparate()
    {
        var results = await Task.WhenAll(
            Task.Run(() => CounterWorkload.CountWithLock(4096, sharedCounter: true)),
            Task.Run(() => CounterWorkload.CountWithInterlocked(128, sharedCounter: true)));

        Assert.Equal([4096 * CounterWorkload.Workers, 128 * CounterWorkload.Workers], results);
    }
}
